using DotNetSkeleton.Modules.WalletModule.DTOs.Requests;
using DotNetSkeleton.Modules.WalletModule.DTOs.Responses;
using DotNetSkeleton.Modules.WalletModule.Services.Interfaces;
using DotNetSkeleton.Shared.Api;
using DotNetSkeleton.Shared.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotNetSkeleton.Modules.WalletModule.Controllers;

[ApiController]
[Route("api/v1/admin/wallet-transactions")]
[Authorize(Roles = "ADMIN")]
public sealed class AdminWalletTransactionsController(
    IAdminWalletTransactionsService walletTransactionsService) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType<ApiResponse<PagedAdminWalletTransactionsResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<PagedAdminWalletTransactionsResponseDto>>> List(
        [FromQuery] ListAdminWalletTransactionsRequestDto request,
        CancellationToken cancellationToken) =>
        OkResponse(await walletTransactionsService.ListAsync(request, cancellationToken));
}
