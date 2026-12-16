namespace DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

public sealed record TopUpOrderDetailResponseDto(int Id, string OrderCode, int CoinAmount, decimal MoneyAmount, string Status, string? TransactionId, DateTimeOffset? PaidAt, DateTimeOffset CreatedAt, PaymentMethodResponseDto PaymentMethod);
