namespace DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

public sealed record WalletTransactionResponseDto(int Id, int CoinAmount, int BalanceAfter, string Type, string? ObjectType, int? ObjectId, DateTimeOffset CreatedAt, string Status);
