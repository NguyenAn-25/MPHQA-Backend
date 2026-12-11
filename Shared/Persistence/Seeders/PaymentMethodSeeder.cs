using DotNetSkeleton.Modules.WalletModule.Entities;
using Microsoft.EntityFrameworkCore;

namespace DotNetSkeleton.Shared.Persistence.Seeders;

public sealed class PaymentMethodSeeder : ISeeder
{
    private static readonly PaymentMethodDefinition[] PaymentMethods =
    [
        new("ZaloPay", "ZALOPAY", "zalopay"),
        new("VNPay", "VNPAY", "vnpay")
    ];

    public int Order => 2;

    public async Task<int> SeedAsync(AppDbContext context)
    {
        var existingNames = await context.PaymentMethods
            .ToListAsync();

        var added = 0;
        foreach (var method in PaymentMethods)
        {
            var existing = existingNames.FirstOrDefault(item =>
                string.Equals(item.Name, method.Name, StringComparison.OrdinalIgnoreCase));
            if (existing is not null)
            {
                if (existing.Code != method.Code)
                    existing.Code = method.Code;
                continue;
            }

            context.PaymentMethods.Add(new PaymentMethodEntity
            {
                Name = method.Name,
                Code = method.Code,
                Icon = method.Icon
            });
            added++;
        }

        await context.SaveChangesAsync();

        return added;
    }

    private sealed record PaymentMethodDefinition(string Name, string Code, string? Icon);
}
