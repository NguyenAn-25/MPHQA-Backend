using DotNetSkeleton.Modules.AuthModule.DTOs.Responses;
using DotNetSkeleton.Modules.AuthModule.Services.Interfaces;
using DotNetSkeleton.Shared.Api;
using DotNetSkeleton.Shared.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotNetSkeleton.Modules.AuthModule.Controllers;

[ApiController]
[Route("api/v1/admin/dashboard")]
public sealed class AdminDashboardController(IAdminDashboardService dashboardService) : ApiControllerBase
{
    [Authorize(Roles = "ADMIN", Policy = "permission:users:read")]
    [HttpGet("overview")]
    [ProducesResponseType<ApiResponse<AdminDashboardOverviewResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<AdminDashboardOverviewResponseDto>>> GetOverview(
        CancellationToken cancellationToken) =>
        OkResponse(await dashboardService.GetOverviewAsync(cancellationToken));
}
