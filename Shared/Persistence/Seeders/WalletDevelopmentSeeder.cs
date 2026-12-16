using DotNetSkeleton.Modules.WalletModule.Entities;
using DotNetSkeleton.Modules.WalletModule.Enums;
using DotNetSkeleton.Modules.WalletModule.Helpers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

namespace DotNetSkeleton.Shared.Persistence.Seeders;

/// <summary>
/// Creates development wallets, top-up orders, and transaction history for every existing user.
/// </summary>
public sealed class WalletDevelopmentSeeder(
    IConfiguration configuration,
    IWebHostEnvironment environment) : ISeeder
{
    private const int MinimumTransactionCount = 20;
    private const int MinimumTopUpTransactionCount = 10;

    public int Order => 5;

    public async Task<int> SeedAsync(AppDbContext context)
    {
        if (!environment.ShouldSeedDevelopmentData(configuration))
            return 0;

        var userIds = await context.Users
            .OrderBy(user => user.Id)
            .Select(user => user.Id)
            .ToListAsync();
        if (userIds.Count == 0)
            return 0;

        // Keep wallet, order, and transaction inserts atomic so startup retries cannot leave orphan top-up orders.
        await using var dbTransaction = await context.Database.BeginTransactionAsync();
        var now = DateTimeOffset.UtcNow;
        var wallets = await context.Wallets
            .OrderBy(wallet => wallet.UserId)
            .ToDictionaryAsync(wallet => wallet.UserId);
        var addedWallets = 0;

        for (var index = 0; index < userIds.Count; index++)
        {
            var userId = userIds[index];
            if (wallets.ContainsKey(userId))
                continue;

            // Most fixture users start with an empty wallet; every fifth user has coins to exercise both cases.
            var balance = index > 0 && index % 5 == 0 ? 150 + index : 0;
            var wallet = new WalletEntity
            {
                UserId = userId,
                Balance = balance,
                CreatedAt = now.AddDays(-90),
                UpdatedAt = now
            };
            context.Wallets.Add(wallet);
            wallets.Add(userId, wallet);
            addedWallets++;
        }

        var completedTransactions = context.WalletTransactions
            .Where(transaction => transaction.ObjectType != WalletObjectType.TopupOrder
                || transaction.ObjectId == null
                || context.TopUpOrders.Any(order => order.Id == transaction.ObjectId && order.Status == "SUCCESS"));
        var transactionCounts = await completedTransactions
            .GroupBy(transaction => transaction.WalletId)
            .Select(group => new { WalletId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.WalletId, item => item.Count);
        var existingTopUps = await completedTransactions
            .Where(transaction => transaction.Type == WalletTransactionType.Topup)
            .OrderBy(transaction => transaction.CreatedAt)
            .ThenBy(transaction => transaction.Id)
            .ToListAsync();
        var topUpCounts = existingTopUps
            .GroupBy(transaction => transaction.WalletId)
            .ToDictionary(group => group.Key, group => group.Count());

        var walletIdsNeedingHistory = wallets.Keys
            .Where(walletId => transactionCounts.GetValueOrDefault(walletId) < MinimumTransactionCount
                || topUpCounts.GetValueOrDefault(walletId) < MinimumTopUpTransactionCount)
            .ToArray();

        // Load only histories for wallets below a fixture minimum to keep repeat runs small.
        var existingTransactions = await completedTransactions
            .AsNoTracking()
            .Where(transaction => walletIdsNeedingHistory.Contains(transaction.WalletId))
            .OrderBy(transaction => transaction.CreatedAt)
            .ThenBy(transaction => transaction.Id)
            .Select(transaction => new ExistingTransaction(
                transaction.WalletId,
                transaction.CoinAmount,
                transaction.BalanceAfter,
                transaction.CreatedAt))
            .ToListAsync();
        var firstTransactions = existingTransactions
            .GroupBy(transaction => transaction.WalletId)
            .ToDictionary(group => group.Key, group => group.First());

        var existingOrders = await context.TopUpOrders.ToListAsync();
        var ordersById = existingOrders.ToDictionary(order => order.Id);
        var linkedOrderIds = new HashSet<int>();
        var topUpsNeedingOrder = new List<WalletTransactionEntity>();
        foreach (var transaction in existingTopUps)
        {
            var linked = transaction.ObjectType == WalletObjectType.TopupOrder
                && transaction.ObjectId is { } orderId
                && ordersById.TryGetValue(orderId, out var order)
                && order.WalletId == transaction.WalletId
                && order.CoinAmount == transaction.CoinAmount
                && order.Status == "SUCCESS"
                && linkedOrderIds.Add(order.Id);
            if (!linked)
                topUpsNeedingOrder.Add(transaction);
        }

        var walletsNeedingNewTopUps = walletIdsNeedingHistory
            .Where(walletId => MinimumTopUpTransactionCount - topUpCounts.GetValueOrDefault(walletId) > 0)
            .ToHashSet();
        var paymentMethods = walletsNeedingNewTopUps.Count == 0 && topUpsNeedingOrder.Count == 0
            ? []
            : await context.PaymentMethods
                .Where(method => method.Code == "ZALOPAY" || method.Code == "VNPAY")
                .OrderBy(method => method.Id)
                .ToListAsync();
        if ((walletsNeedingNewTopUps.Count > 0 || topUpsNeedingOrder.Count > 0) && paymentMethods.Count == 0)
            throw new InvalidOperationException("WalletDevelopmentSeeder requires the seeded ZALOPAY or VNPAY payment methods.");

        var coinPrice = WalletPricing.VndPerCoin;

        var addedTopUpOrders = 0;
        var orderLinksForExistingTransactions = new List<(WalletTransactionEntity Transaction, TopUpOrderEntity Order)>();
        var paymentMethodIndex = 0;
        foreach (var transaction in topUpsNeedingOrder)
        {
            TopUpOrderEntity order;
            if (transaction.ObjectId is { } existingOrderId
                && ordersById.TryGetValue(existingOrderId, out var existingOrder)
                && existingOrder.OrderCode.StartsWith("DEV-TOPUP-", StringComparison.Ordinal)
                && !linkedOrderIds.Contains(existingOrder.Id))
            {
                // Keep old fixture IDs stable while repairing their fields from the TOPUP ledger row.
                order = existingOrder;
                order.WalletId = transaction.WalletId;
                order.CoinAmount = transaction.CoinAmount;
                order.MoneyAmount = transaction.CoinAmount * coinPrice;
                order.CreatedAt = transaction.CreatedAt;
                order.PaidAt = transaction.CreatedAt;
                order.Status = "SUCCESS";
                order.TransactionId ??= $"DEV-{Guid.NewGuid():N}".ToUpperInvariant();
                if (!paymentMethods.Any(method => method.Id == order.PaymentMethodId))
                    order.PaymentMethodId = paymentMethods[paymentMethodIndex++ % paymentMethods.Count].Id;
            }
            else
            {
                order = CreateSuccessfulTopUpOrder(
                    transaction.WalletId,
                    transaction.CoinAmount,
                    transaction.CreatedAt,
                    coinPrice,
                    paymentMethods[paymentMethodIndex++ % paymentMethods.Count]);
                context.TopUpOrders.Add(order);
                addedTopUpOrders++;
            }

            if (order.Id > 0)
                linkedOrderIds.Add(order.Id);
            orderLinksForExistingTransactions.Add((transaction, order));
        }

        // Remove stale fixture orders that no longer have a TOPUP ledger row; leave user-created orders untouched.
        var orphanedFixtureOrders = existingOrders
            .Where(order => order.OrderCode.StartsWith("DEV-TOPUP-", StringComparison.Ordinal)
                && !linkedOrderIds.Contains(order.Id))
            .ToList();
        if (orphanedFixtureOrders.Count > 0)
            context.TopUpOrders.RemoveRange(orphanedFixtureOrders);

        var plans = new List<WalletHistoryPlan>();
        var addedTransactions = 0;
        foreach (var walletId in walletIdsNeedingHistory)
        {
            var transactionCount = transactionCounts.GetValueOrDefault(walletId);
            var topUpCount = topUpCounts.GetValueOrDefault(walletId);
            var missingTopUpCount = Math.Max(0, MinimumTopUpTransactionCount - topUpCount);
            var missingTransactionCount = Math.Max(0, MinimumTransactionCount - transactionCount);
            var movementCount = missingTopUpCount > 0
                ? Math.Max(missingTransactionCount, missingTopUpCount + 1)
                : missingTransactionCount;
            if (movementCount == 0)
                continue;

            var wallet = wallets[walletId];
            firstTransactions.TryGetValue(walletId, out var firstTransaction);
            var targetBalance = firstTransaction is null
                ? wallet.Balance
                : GetBalanceBefore(firstTransaction, wallet.Balance);
            var movements = CreateMovements(walletId, movementCount, missingTopUpCount);
            var startingBalance = checked(targetBalance - movements.Sum(movement => movement.Amount));
            var oldestDate = firstTransaction is null
                ? now.AddMinutes(-5).AddDays(-(movementCount - 1))
                : firstTransaction.CreatedAt.AddDays(-movementCount);

            foreach (var movement in movements.Where(movement => movement.Type == WalletTransactionType.Topup))
            {
                var orderDate = oldestDate.AddDays(movements.IndexOf(movement));
                var order = CreateSuccessfulTopUpOrder(
                    walletId,
                    movement.Amount,
                    orderDate,
                    coinPrice,
                    paymentMethods[paymentMethodIndex++ % paymentMethods.Count]);
                movement.Order = order;
                context.TopUpOrders.Add(order);
                addedTopUpOrders++;
            }

            plans.Add(new WalletHistoryPlan(wallet, movements, startingBalance, oldestDate));
            addedTransactions += movements.Count;
        }

        if (addedWallets > 0 || addedTopUpOrders > 0 || orphanedFixtureOrders.Count > 0)
            await context.SaveChangesAsync();

        foreach (var (transaction, order) in orderLinksForExistingTransactions)
        {
            transaction.ObjectType = WalletObjectType.TopupOrder;
            transaction.ObjectId = order.Id;
        }

        foreach (var plan in plans)
        {
            var balance = plan.StartingBalance;
            for (var index = 0; index < plan.Movements.Count; index++)
            {
                var movement = plan.Movements[index];
                balance = checked(balance + movement.Amount);
                var createdAt = plan.OldestDate.AddDays(index);
                var isTopUp = movement.Type == WalletTransactionType.Topup;
                context.WalletTransactions.Add(new WalletTransactionEntity
                {
                    WalletId = plan.Wallet.UserId,
                    CoinAmount = movement.Amount,
                    BalanceAfter = balance,
                    Type = movement.Type,
                    ObjectType = isTopUp ? WalletObjectType.TopupOrder : null,
                    ObjectId = isTopUp ? movement.Order!.Id : null,
                    CreatedAt = createdAt
                });
                if (plan.Wallet.CreatedAt > createdAt)
                    plan.Wallet.CreatedAt = createdAt;
            }
        }

        if (addedTransactions > 0 || orderLinksForExistingTransactions.Count > 0)
            await context.SaveChangesAsync();
        await dbTransaction.CommitAsync();

        return addedWallets + addedTopUpOrders + addedTransactions;
    }

    private static TopUpOrderEntity CreateSuccessfulTopUpOrder(
        int walletId,
        int coinAmount,
        DateTimeOffset createdAt,
        decimal coinPrice,
        PaymentMethodEntity paymentMethod)
    {
        var amount = Math.Abs((long)coinAmount);
        return new TopUpOrderEntity
        {
            CoinAmount = checked((int)amount),
            MoneyAmount = amount * coinPrice,
            OrderCode = $"DEV-TOPUP-{walletId}-{Guid.NewGuid():N}".ToUpperInvariant(),
            PaidAt = createdAt,
            CreatedAt = createdAt,
            Status = "SUCCESS",
            TransactionId = $"DEV-{Guid.NewGuid():N}".ToUpperInvariant(),
            WalletId = walletId,
            PaymentMethodId = paymentMethod.Id
        };
    }

    private static int GetBalanceBefore(ExistingTransaction transaction, int fallbackBalance)
    {
        var balance = (long)transaction.BalanceAfter - transaction.CoinAmount;
        return balance is >= 0 and <= int.MaxValue ? (int)balance : fallbackBalance;
    }

    private static List<TransactionMovement> CreateMovements(int walletId, int count, int topUpCount)
    {
        var movements = new List<TransactionMovement>(count);
        for (var index = 0; index < topUpCount; index++)
            movements.Add(new TransactionMovement(20 + (walletId + index * 7) % 26, WalletTransactionType.Topup));

        var remainingCount = count - topUpCount;
        var refundCount = remainingCount >= 3 ? Math.Min(2, remainingCount - 1) : 0;
        for (var index = 0; index < refundCount; index++)
            movements.Add(new TransactionMovement(8 + (walletId + index * 5) % 13, WalletTransactionType.Refund));

        var debitCount = count - movements.Count;
        if (debitCount == 0)
            return movements;

        var positiveTotal = movements.Sum(movement => movement.Amount);
        var totalDebit = positiveTotal > 0 ? positiveTotal + 10 : debitCount * 12;
        var debitAmounts = Enumerable.Range(0, debitCount)
            .Select(index => totalDebit / debitCount + (index < totalDebit % debitCount ? 1 : 0))
            .ToArray();
        for (var index = 0; index < debitAmounts.Length; index++)
        {
            movements.Add(new TransactionMovement(
                -debitAmounts[index],
                index % 2 == 0 ? WalletTransactionType.PostFee : WalletTransactionType.ConnectionFee));
        }

        return movements;
    }

    private sealed record ExistingTransaction(int WalletId, int CoinAmount, int BalanceAfter, DateTimeOffset CreatedAt);
    private sealed record WalletHistoryPlan(
        WalletEntity Wallet,
        List<TransactionMovement> Movements,
        int StartingBalance,
        DateTimeOffset OldestDate);

    private sealed class TransactionMovement(int amount, WalletTransactionType type)
    {
        public int Amount { get; } = amount;
        public WalletTransactionType Type { get; } = type;
        public TopUpOrderEntity? Order { get; set; }
    }
}
