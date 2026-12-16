using DotNetSkeleton.Shared.Exceptions;

namespace DotNetSkeleton.Modules.WalletModule.Exceptions;

public sealed class InvalidTopUpAmountException()
    : AppException(StatusCodes.Status400BadRequest,
        "Số tiền nạp không khớp tỷ giá xu hoặc không phải số VND nguyên.", "invalid_topup_amount");
