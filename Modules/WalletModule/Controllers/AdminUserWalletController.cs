using DotNetSkeleton.Modules.WalletModule.DTOs.Requests;
using DotNetSkeleton.Modules.WalletModule.DTOs.Responses;
using DotNetSkeleton.Modules.WalletModule.Services.Interfaces;
using DotNetSkeleton.Shared.Api;
using DotNetSkeleton.Shared.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotNetSkeleton.Modules.WalletModule.Controllers;

[ApiController]
[Route("api/v1/admin/users/{userId:int}/wallet")]
[Authorize(Roles = "ADMIN")]
public sealed class AdminUserWalletController(
    IAdminWalletTransactionsService walletTransactionsService) : ApiControllerBase
{
    [HttpGet]
    [Authorize(Roles = "ADMIN", Policy = "permission:users:read")]
    [ProducesResponseType<ApiResponse<AdminUserWalletResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<AdminUserWalletResponseDto>>> Get(
        int userId,
        [FromQuery] GetAdminUserWalletRequestDto request,
        CancellationToken cancellationToken) =>
        OkResponse(await walletTransactionsService.GetUserWalletAsync(
            userId,
            request,
            cancellationToken));

    [HttpPost("refund")]
    [Authorize(Roles = "ADMIN", Policy = "permission:users:update")]
    [ProducesResponseType<ApiResponse<AdminWalletRefundResponseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<AdminWalletRefundResponseDto>>> Refund(
        int userId,
        [FromBody] AdminWalletRefundRequestDto request,
        CancellationToken cancellationToken) =>
        CreatedResponse(await walletTransactionsService.RefundUserAsync(
            userId,
            request,
            cancellationToken));
}
