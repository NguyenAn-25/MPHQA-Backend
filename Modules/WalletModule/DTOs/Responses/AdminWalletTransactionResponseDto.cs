using DotNetSkeleton.Modules.WalletModule.Enums;

namespace DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

public sealed record AdminWalletTransactionResponseDto(
    int Id,
    int UserId,
    Guid UserPublicId,
    string UserPhone,
    string? UserFullname,
    int CoinAmount,
    int BalanceAfter,
    WalletTransactionType Type,
    WalletObjectType? ObjectType,
    int? ObjectId,
    DateTimeOffset CreatedAt);
