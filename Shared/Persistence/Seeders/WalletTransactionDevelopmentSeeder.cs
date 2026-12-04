using DotNetSkeleton.Modules.WalletModule.Entities;
using DotNetSkeleton.Modules.WalletModule.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

namespace DotNetSkeleton.Shared.Persistence.Seeders;

/// <summary>
/// Adds append-only development ledger entries for the sample wallet.
/// </summary>
public sealed class WalletTransactionDevelopmentSeeder(
    IConfiguration configuration,
    IWebHostEnvironment environment) : ISeeder
{
    private const string SampleUserPhone = "+12025550100";
    private const int SampleTransactionAmount = 10;

    public int Order => 8;

    public async Task<int> SeedAsync(AppDbContext context)
    {
        if (!environment.ShouldSeedDevelopmentData(configuration))
            return 0;

        var user = await context.Users
            .SingleOrDefaultAsync(candidate => candidate.Phone == SampleUserPhone);
        if (user is null)
            throw new InvalidOperationException(
                $"WalletTransactionDevelopmentSeeder requires the development sample user {SampleUserPhone}.");

        var wallet = await context.Wallets
            .SingleOrDefaultAsync(candidate => candidate.UserId == user.Id);
        if (wallet is null)
            throw new InvalidOperationException(
                $"WalletTransactionDevelopmentSeeder requires a wallet for {SampleUserPhone}.");

        var job = await context.Jobs
            .Where(candidate => candidate.CreatedBy == user.Id)
            .OrderBy(candidate => candidate.Id)
            .FirstOrDefaultAsync();
        if (job is null)
            return 0;

        var alreadySeeded = await context.WalletTransactions.AnyAsync(transaction =>
            transaction.WalletId == wallet.UserId &&
            transaction.ObjectType == WalletObjectType.Job &&
            transaction.ObjectId == job.Id &&
            (transaction.Type == WalletTransactionType.PostFee ||
             transaction.Type == WalletTransactionType.Refund));
        if (alreadySeeded || wallet.Balance < SampleTransactionAmount)
            return 0;

        var now = DateTimeOffset.UtcNow;
        context.WalletTransactions.AddRange(
            new WalletTransactionEntity
            {
                WalletId = wallet.UserId,
                CoinAmount = -SampleTransactionAmount,
                BalanceAfter = wallet.Balance - SampleTransactionAmount,
                Type = WalletTransactionType.PostFee,
                ObjectType = WalletObjectType.Job,
                ObjectId = job.Id,
                CreatedAt = now.AddMinutes(-1)
            },
            new WalletTransactionEntity
            {
                WalletId = wallet.UserId,
                CoinAmount = SampleTransactionAmount,
                BalanceAfter = wallet.Balance,
                Type = WalletTransactionType.Refund,
                ObjectType = WalletObjectType.Job,
                ObjectId = job.Id,
                CreatedAt = now
            });

        await context.SaveChangesAsync();
        return 2;
    }
}
