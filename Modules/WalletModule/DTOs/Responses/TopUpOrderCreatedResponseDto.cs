namespace DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

public sealed record TopUpOrderCreatedResponseDto(int Id, string OrderCode, int CoinAmount, decimal MoneyAmount, string Status, string? PaymentUrl, string? QrCode, DateTimeOffset CreatedAt);
