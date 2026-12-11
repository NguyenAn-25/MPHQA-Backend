using DotNetSkeleton.Modules.WalletModule.Entities;
using DotNetSkeleton.Modules.WalletModule.Enums;
using DotNetSkeleton.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DotNetSkeleton.Modules.WalletModule.Services;

public sealed class TopUpSettlementService(AppDbContext context)
{
    public async Task<string> CompleteAsync(
        string orderCode,
        string methodCode,
        decimal amount,
        bool success,
        string? transactionId,
        CancellationToken ct,
        DateTimeOffset? paidAt = null)
    {
        await using var tx = await context.Database.BeginTransactionAsync(ct);
        var order = await context.TopUpOrders.FromSqlInterpolated($"SELECT * FROM topup_orders WHERE order_code = {orderCode} FOR UPDATE")
            .Include(x => x.PaymentMethod).SingleOrDefaultAsync(ct);
        if (order is null || order.PaymentMethod.Code != methodCode) return "not_found";
        if (order.MoneyAmount != amount) return "invalid_amount";
        if (order.Status != "PENDING") return "already_processed";
        if (success)
        {
            if (string.IsNullOrWhiteSpace(transactionId)) return "invalid_transaction";
            var settledAt = paidAt?.ToUniversalTime() ?? DateTimeOffset.UtcNow;
            var wallet = await context.Wallets.FromSqlInterpolated($"SELECT * FROM wallets WHERE user_id = {order.WalletId} FOR UPDATE").SingleAsync(ct);
            wallet.Balance = checked(wallet.Balance + order.CoinAmount);
            wallet.UpdatedAt = settledAt;
            var walletTransaction = await context.WalletTransactions.SingleOrDefaultAsync(transaction =>
                transaction.WalletId == wallet.UserId
                && transaction.Type == WalletTransactionType.Topup
                && transaction.ObjectType == WalletObjectType.TopupOrder
                && transaction.ObjectId == order.Id, ct);
            if (walletTransaction is null)
            {
                context.WalletTransactions.Add(new WalletTransactionEntity
                {
                    WalletId = wallet.UserId,
                    CoinAmount = order.CoinAmount,
                    BalanceAfter = wallet.Balance,
                    Type = WalletTransactionType.Topup,
                    ObjectType = WalletObjectType.TopupOrder,
                    ObjectId = order.Id,
                    CreatedAt = settledAt
                });
            }
            else
            {
                walletTransaction.CoinAmount = order.CoinAmount;
                walletTransaction.BalanceAfter = wallet.Balance;
                walletTransaction.CreatedAt = settledAt;
            }
            order.TransactionId = transactionId;
            order.PaidAt = settledAt;
            order.Status = "SUCCESS";
        }
        else order.Status = "FAILED";
        await context.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return "ok";
    }

}
