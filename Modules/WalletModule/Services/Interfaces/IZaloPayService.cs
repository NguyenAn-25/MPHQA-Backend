using DotNetSkeleton.Modules.WalletModule.DTOs.Requests;
using DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

namespace DotNetSkeleton.Modules.WalletModule.Services.Interfaces;

public interface IZaloPayService : IPaymentGatewayService
{
    Task<ZaloPayCallbackResponseDto> HandleCallbackAsync(
        ZaloPayCallbackRequestDto request,
        CancellationToken cancellationToken);
    bool VerifyRedirectSignature(ZaloPayRedirectRequestDto request);
    Task<bool> ReconcileSuccessfulRedirectAsync(
        ZaloPayRedirectRequestDto request,
        string orderCode,
        CancellationToken cancellationToken);
    int? GetTopUpOrderId(string? appTransId);
}
