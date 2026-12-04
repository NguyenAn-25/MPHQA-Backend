using DotNetSkeleton.Modules.WalletModule.DTOs.Requests;
using DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

namespace DotNetSkeleton.Modules.WalletModule.Services.Interfaces;

public interface IAdminWalletTransactionsService
{
    Task<PagedAdminWalletTransactionsResponseDto> ListAsync(
        ListAdminWalletTransactionsRequestDto request,
        CancellationToken cancellationToken);

    Task<AdminUserWalletResponseDto> GetUserWalletAsync(
        int userId,
        GetAdminUserWalletRequestDto request,
        CancellationToken cancellationToken);

    Task<AdminWalletRefundResponseDto> RefundUserAsync(
        int userId,
        AdminWalletRefundRequestDto request,
        CancellationToken cancellationToken);
}
