using DotNetSkeleton.Modules.WalletModule.DTOs.Requests;
using DotNetSkeleton.Modules.WalletModule.DTOs.Responses;
using DotNetSkeleton.Modules.WalletModule.Entities;
using DotNetSkeleton.Modules.WalletModule.Enums;
using DotNetSkeleton.Modules.WalletModule.Exceptions;
using DotNetSkeleton.Modules.WalletModule.Services.Interfaces;
using DotNetSkeleton.Modules.WalletModule.Helpers;
using DotNetSkeleton.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DotNetSkeleton.Modules.WalletModule.Services;

public sealed class TopUpOrderService(
    AppDbContext context,
    IEnumerable<IPaymentGatewayService> gateways,
    ILogger<TopUpOrderService> logger) : ITopUpOrderService
{
    public async Task<TopUpOrderCreatedResponseDto?> CreateAsync(int userId, CreateTopUpOrderRequestDto request, string ipAddress, CancellationToken ct)
    {
        var method = await context.PaymentMethods.SingleOrDefaultAsync(x => x.Id == request.PaymentMethodId, ct);
        if (method is null) return null;
        var gateway = gateways.SingleOrDefault(x => x.Code == method.Code);
        if (gateway is null)
        {
            logger.LogWarning(
                "No payment gateway is registered for payment method {PaymentMethodId} with code {PaymentMethodCode}.",
                method.Id,
                method.Code);
            throw new PaymentConfigurationException();
        }

        if (!gateway.IsConfigured)
        {
            logger.LogWarning("Payment gateway {PaymentGatewayCode} is not configured.", gateway.Code);
            throw new PaymentConfigurationException();
        }
        if (!WalletPricing.HasValidTopUpAmount(request.CoinAmount, request.MoneyAmount))
            throw new InvalidTopUpAmountException();
        if (request.MoneyAmount > 9_999_999_999m) throw new InvalidTopUpAmountException();

        var now = DateTimeOffset.UtcNow;
        TopUpOrderEntity order;
        await using (var createTransaction = await context.Database.BeginTransactionAsync(ct))
        {
            await context.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO wallets (user_id, balance, created_at, updated_at) VALUES ({userId}, 0, {now}, {now}) ON CONFLICT (user_id) DO NOTHING", ct);
            var wallet = await context.Wallets
                .FromSqlInterpolated($"SELECT * FROM wallets WHERE user_id = {userId} FOR UPDATE")
                .SingleAsync(ct);
            order = new TopUpOrderEntity
            {
                WalletId = userId,
                PaymentMethodId = method.Id,
                PaymentMethod = method,
                CoinAmount = request.CoinAmount,
                MoneyAmount = request.MoneyAmount,
                OrderCode = "TU" + Guid.NewGuid().ToString("N").ToUpperInvariant(),
                CreatedAt = now
            };
            context.TopUpOrders.Add(order);
            await context.SaveChangesAsync(ct);
            context.WalletTransactions.Add(new WalletTransactionEntity
            {
                WalletId = userId,
                CoinAmount = order.CoinAmount,
                BalanceAfter = wallet.Balance,
                Type = WalletTransactionType.Topup,
                ObjectType = WalletObjectType.TopupOrder,
                ObjectId = order.Id,
                CreatedAt = now
            });
            await context.SaveChangesAsync(ct);
            await createTransaction.CommitAsync(ct);
        }

        try
        {
            var (url, qr) = await gateway.CreatePaymentAsync(order, ipAddress, ct);
            return new(order.Id, order.OrderCode, order.CoinAmount, order.MoneyAmount, order.Status, url, qr, order.CreatedAt);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            logger.LogError(
                ex,
                "Payment gateway {PaymentGatewayCode} failed to create payment for top-up order {OrderCode}.",
                gateway.Code,
                order.OrderCode);
            await context.TopUpOrders
                .Where(existing => existing.Id == order.Id && existing.Status == "PENDING")
                .ExecuteUpdateAsync(update => update.SetProperty(existing => existing.Status, "FAILED"), ct);
            throw new PaymentGatewayException();
        }
    }

    public async Task<TopUpOrderDetailResponseDto?> GetOrderAsync(string idOrCode, CancellationToken ct)
    {
        var query = context.TopUpOrders.AsNoTracking().Include(x => x.PaymentMethod).AsQueryable();
        var order = int.TryParse(idOrCode, out var id)
            ? await query.SingleOrDefaultAsync(x => x.Id == id, ct)
            : await query.SingleOrDefaultAsync(x => x.OrderCode == idOrCode, ct);
        return order is null ? null : new(order.Id, order.OrderCode, order.CoinAmount, order.MoneyAmount,
            order.Status, order.TransactionId, order.PaidAt, order.CreatedAt,
            new(order.PaymentMethod.Id, order.PaymentMethod.Name, order.PaymentMethod.Code, order.PaymentMethod.Icon));
    }

    public async Task<int?> GetOrderOwnerAsync(string idOrCode, CancellationToken ct) => int.TryParse(idOrCode, out var id)
        ? await context.TopUpOrders.Where(x => x.Id == id).Select(x => (int?)x.WalletId).SingleOrDefaultAsync(ct)
        : await context.TopUpOrders.Where(x => x.OrderCode == idOrCode).Select(x => (int?)x.WalletId).SingleOrDefaultAsync(ct);
}
