using DotNetSkeleton.Modules.WalletModule.Enums;

namespace DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

public sealed record AdminWalletRefundResponseDto(
    int UserId,
    int Balance,
    int TransactionId,
    int CoinAmount,
    WalletTransactionType Type,
    WalletObjectType ObjectType,
    int ObjectId,
    DateTimeOffset CreatedAt);
