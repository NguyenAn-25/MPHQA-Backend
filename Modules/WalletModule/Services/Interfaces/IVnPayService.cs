using DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

namespace DotNetSkeleton.Modules.WalletModule.Services.Interfaces;

public interface IVnPayService : IPaymentGatewayService
{
    bool VerifySignature(IReadOnlyDictionary<string, string> values);
    Task<VnPayIpnResponseDto> HandleIpnAsync(
        IReadOnlyDictionary<string, string> values,
        CancellationToken cancellationToken);
}
