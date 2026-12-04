namespace DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

public sealed record PagedAdminWalletTransactionsResponseDto(
    IReadOnlyList<AdminWalletTransactionResponseDto> Items,
    int Page,
    int PageSize,
    int TotalCount);
