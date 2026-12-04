using DotNetSkeleton.Modules.WalletModule.DTOs.Requests;
using DotNetSkeleton.Modules.WalletModule.DTOs.Responses;
using DotNetSkeleton.Modules.WalletModule.Entities;
using DotNetSkeleton.Modules.WalletModule.Services.Interfaces;
using DotNetSkeleton.Modules.AuthModule.Exceptions;
using DotNetSkeleton.Modules.JobModule.Exceptions;
using DotNetSkeleton.Modules.WalletModule.Exceptions;
using DotNetSkeleton.Shared.Pagination;
using DotNetSkeleton.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DotNetSkeleton.Modules.WalletModule.Services;

public sealed class AdminWalletTransactionsService(AppDbContext context) : IAdminWalletTransactionsService
{
    public async Task<PagedAdminWalletTransactionsResponseDto> ListAsync(
        ListAdminWalletTransactionsRequestDto request,
        CancellationToken cancellationToken)
    {
        var pagination = request.GetPaginationOptions();
        var query = context.WalletTransactions.AsNoTracking();

        if (request.Type is { } type)
            query = query.Where(transaction => transaction.Type == type);
        if (request.UserId is { } userId)
            query = query.Where(transaction => transaction.Wallet.UserId == userId);
        if (request.CreatedFrom is { } createdFrom)
            query = query.Where(transaction => transaction.CreatedAt >= createdFrom);
        if (request.CreatedTo is { } createdTo)
            query = query.Where(transaction => transaction.CreatedAt <= createdTo);

        return await ToPagedResponseAsync(query, pagination, cancellationToken);
    }

    public async Task<AdminUserWalletResponseDto> GetUserWalletAsync(
        int userId,
        GetAdminUserWalletRequestDto request,
        CancellationToken cancellationToken)
    {
        var userExists = await context.Users.AnyAsync(user => user.Id == userId, cancellationToken);
        if (!userExists)
            throw new AuthUserNotFoundException();

        var balance = await context.Wallets
            .Where(wallet => wallet.UserId == userId)
            .Select(wallet => (int?)wallet.Balance)
            .SingleOrDefaultAsync(cancellationToken) ?? 0;

        var pagination = request.GetPaginationOptions();
        var transactions = await ToPagedResponseAsync(
            context.WalletTransactions
                .AsNoTracking()
                .Where(transaction => transaction.Wallet.UserId == userId),
            pagination,
            cancellationToken);

        return new AdminUserWalletResponseDto(userId, balance, transactions);
    }

    public async Task<AdminWalletRefundResponseDto> RefundUserAsync(
        int userId,
        AdminWalletRefundRequestDto request,
        CancellationToken cancellationToken)
    {
        var coinAmount = request.CoinAmount!.Value;
        var objectId = request.ObjectId!.Value;

        if (!await context.Users.AnyAsync(user => user.Id == userId, cancellationToken))
            throw new AuthUserNotFoundException();
        if (!await context.Jobs.AnyAsync(job => job.Id == objectId, cancellationToken))
            throw new JobNotFoundException();

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        await context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO wallets (user_id, balance) VALUES ({userId}, 0) ON CONFLICT (user_id) DO NOTHING",
            cancellationToken);

        var wallet = await context.Wallets
            .FromSqlInterpolated($"SELECT * FROM wallets WHERE user_id = {userId} FOR UPDATE")
            .SingleAsync(cancellationToken);
        if (wallet.Balance > int.MaxValue - coinAmount)
            throw new WalletBalanceOverflowException();

        wallet.Balance += coinAmount;
        var now = DateTimeOffset.UtcNow;
        var walletTransaction = new WalletTransactionEntity
        {
            WalletId = userId,
            CoinAmount = coinAmount,
            BalanceAfter = wallet.Balance,
            Type = Enums.WalletTransactionType.Refund,
            ObjectType = Enums.WalletObjectType.Job,
            ObjectId = objectId,
            CreatedAt = now
        };

        context.WalletTransactions.Add(walletTransaction);
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new AdminWalletRefundResponseDto(
            userId,
            wallet.Balance,
            walletTransaction.Id,
            coinAmount,
            Enums.WalletTransactionType.Refund,
            Enums.WalletObjectType.Job,
            objectId,
            now);
    }

    private async Task<PagedAdminWalletTransactionsResponseDto> ToPagedResponseAsync(
        IQueryable<WalletTransactionEntity> query,
        PaginationOptions pagination,
        CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        IQueryable<WalletTransactionEntity> transactionsQuery = query
            .OrderByDescending(transaction => transaction.CreatedAt)
            .ThenByDescending(transaction => transaction.Id);

        if (pagination.IsEnabled)
        {
            var offset = ((long)pagination.Page - 1) * pagination.PageSize;
            if (offset > int.MaxValue)
                return new PagedAdminWalletTransactionsResponseDto(
                    [], pagination.Page, pagination.PageSize, totalCount);

            transactionsQuery = transactionsQuery.Skip((int)offset).Take(pagination.PageSize);
        }

        var transactions = await transactionsQuery
            .Select(transaction => new AdminWalletTransactionResponseDto(
                transaction.Id,
                transaction.Wallet.UserId,
                transaction.Wallet.User.PublicId,
                transaction.Wallet.User.Phone,
                context.Profiles
                    .Where(profile => profile.UserId == transaction.Wallet.UserId)
                    .Select(profile => profile.Fullname)
                    .SingleOrDefault(),
                transaction.CoinAmount,
                transaction.BalanceAfter,
                transaction.Type,
                transaction.ObjectType,
                transaction.ObjectId,
                transaction.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedAdminWalletTransactionsResponseDto(
            transactions,
            pagination.Page,
            pagination.IsEnabled ? pagination.PageSize : transactions.Count,
            totalCount);
    }
}
