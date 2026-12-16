using System.ComponentModel.DataAnnotations;

namespace DotNetSkeleton.Modules.WalletModule.DTOs.Requests;

public sealed record CreateTopUpOrderRequestDto(
    [param: Range(1, int.MaxValue)] int PaymentMethodId,
    [param: Range(1, int.MaxValue)] int CoinAmount,
    [param: Range(typeof(decimal), "0.01", "9999999999999.99", ParseLimitsInInvariantCulture = true)] decimal MoneyAmount);
