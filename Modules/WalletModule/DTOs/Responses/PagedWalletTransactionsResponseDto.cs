namespace DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

public sealed record PagedWalletTransactionsResponseDto(IReadOnlyList<WalletTransactionResponseDto> Items, int Page, int PageSize, int TotalCount);
