using DotNetSkeleton.Shared.Exceptions;

namespace DotNetSkeleton.Modules.WalletModule.Exceptions;

public sealed class PaymentGatewayException()
    : AppException(StatusCodes.Status503ServiceUnavailable,
        "Không thể tạo liên kết thanh toán. Vui lòng thử lại.", "payment_gateway_unavailable");
