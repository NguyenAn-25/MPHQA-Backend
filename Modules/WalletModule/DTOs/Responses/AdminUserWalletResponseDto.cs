namespace DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

public sealed record AdminUserWalletResponseDto(
    int UserId,
    int Balance,
    PagedAdminWalletTransactionsResponseDto Transactions);
