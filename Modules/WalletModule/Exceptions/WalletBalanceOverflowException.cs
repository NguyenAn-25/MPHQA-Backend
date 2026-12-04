using DotNetSkeleton.Shared.Exceptions;

namespace DotNetSkeleton.Modules.WalletModule.Exceptions;

public sealed class WalletBalanceOverflowException()
    : AppException(
        StatusCodes.Status409Conflict,
        "Số dư ví vượt quá giới hạn cho phép.",
        "wallet_balance_overflow");
