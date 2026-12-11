using DotNetSkeleton.Modules.WalletModule.DTOs.Responses;
using DotNetSkeleton.Modules.WalletModule.Enums;
using DotNetSkeleton.Modules.WalletModule.Services.Interfaces;
using DotNetSkeleton.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DotNetSkeleton.Modules.WalletModule.Services;

public sealed class WalletService(AppDbContext context) : IWalletService
{
    public async Task<WalletResponseDto?> GetWalletAsync(int userId, CancellationToken ct) =>
        await context.Wallets.AsNoTracking().Where(x => x.UserId == userId)
            .Select(x => new WalletResponseDto(x.UserId, x.UserId, x.Balance, x.CreatedAt, x.UpdatedAt))
            .SingleOrDefaultAsync(ct);

    public async Task<PagedWalletTransactionsResponseDto> GetTransactionsAsync(int userId, int page, int pageSize, WalletTransactionType? type, CancellationToken ct)
    {
        var query = context.WalletTransactions.AsNoTracking().Where(x => x.WalletId == userId);
        if (type.HasValue) query = query.Where(x => x.Type == type.Value);
        var count = await query.CountAsync(ct);
        var rows = await query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var topUpOrderIds = rows
            .Where(x => x.Type == WalletTransactionType.Topup
                && x.ObjectType == WalletObjectType.TopupOrder
                && x.ObjectId.HasValue)
            .Select(x => x.ObjectId!.Value)
            .Distinct()
            .ToArray();
        var topUpStatuses = topUpOrderIds.Length == 0
            ? new Dictionary<int, string>()
            : await context.TopUpOrders.AsNoTracking()
                .Where(order => order.WalletId == userId && topUpOrderIds.Contains(order.Id))
                .ToDictionaryAsync(order => order.Id, order => order.Status, ct);
        return new(rows.Select(x => new WalletTransactionResponseDto(x.Id, x.CoinAmount, x.BalanceAfter,
            TransactionType(x.Type), x.ObjectType is null ? null : ObjectType(x.ObjectType.Value), x.ObjectId, x.CreatedAt,
            x.Type == WalletTransactionType.Topup && x.ObjectType == WalletObjectType.TopupOrder && x.ObjectId is { } orderId
                ? topUpStatuses.GetValueOrDefault(orderId, "SUCCESS")
                : "SUCCESS")).ToList(),
            page, pageSize, count);
    }

    public static bool TryParseType(string? value, out WalletTransactionType? type)
    {
        type = value switch
        {
            null or "" => null,
            "TOPUP" => WalletTransactionType.Topup,
            "POST_FEE" => WalletTransactionType.PostFee,
            "CONNECTION_FEE" => WalletTransactionType.ConnectionFee,
            "REFUND" => WalletTransactionType.Refund,
            _ => null
        };
        return string.IsNullOrEmpty(value) || type.HasValue;
    }
    private static string TransactionType(WalletTransactionType type) => type switch
    {
        WalletTransactionType.Topup => "TOPUP",
        WalletTransactionType.PostFee => "POST_FEE",
        WalletTransactionType.ConnectionFee => "CONNECTION_FEE",
        _ => "REFUND"
    };
    private static string ObjectType(WalletObjectType type) => type switch
    {
        WalletObjectType.TopupOrder => "TOPUP_ORDER",
        WalletObjectType.Job => "JOB",
        _ => "APPLICATION"
    };
}
