using DotNetSkeleton.Modules.WalletModule.Entities;

namespace DotNetSkeleton.Modules.WalletModule.Services.Interfaces;

public interface IPaymentGatewayService
{
    string Code { get; }
    bool IsConfigured { get; }
    Task<(string Url, string? QrCode)> CreatePaymentAsync(
        TopUpOrderEntity order,
        string ipAddress,
        CancellationToken cancellationToken);
}
