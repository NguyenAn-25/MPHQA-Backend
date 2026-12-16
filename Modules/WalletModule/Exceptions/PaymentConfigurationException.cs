using DotNetSkeleton.Shared.Exceptions;

namespace DotNetSkeleton.Modules.WalletModule.Exceptions;

public sealed class PaymentConfigurationException()
    : AppException(StatusCodes.Status503ServiceUnavailable,
        "Cổng thanh toán chưa được cấu hình.", "payment_configuration_missing");
