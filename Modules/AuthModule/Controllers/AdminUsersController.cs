using DotNetSkeleton.Modules.AuthModule.DTOs.Requests;
using DotNetSkeleton.Modules.AuthModule.DTOs.Responses;
using DotNetSkeleton.Modules.AuthModule.Enums;
using DotNetSkeleton.Modules.AuthModule.Services.Interfaces;
using DotNetSkeleton.Modules.ProfileModule.Services.Interfaces;
using DotNetSkeleton.Shared.Api;
using DotNetSkeleton.Shared.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotNetSkeleton.Modules.AuthModule.Controllers;

[ApiController]
[Route("api/v1/admin/users")]
public sealed class AdminUsersController(
    IUsersService usersService,
    IProfilesService profilesService) : ApiControllerBase
{
    [Authorize(Roles = "ADMIN", Policy = "permission:users:read")]
    [HttpGet]
    [ProducesResponseType<ApiResponse<PagedAdminUsersResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<PagedAdminUsersResponseDto>>> List(
        [FromQuery] ListAdminUsersRequestDto request,
        CancellationToken cancellationToken) =>
        OkResponse(await usersService.ListAdminAsync(request, cancellationToken));

    [Authorize(Roles = "ADMIN", Policy = "permission:users:read")]
    [HttpGet("{id:int}")]
    [ProducesResponseType<ApiResponse<AdminUserDetailResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<AdminUserDetailResponseDto>>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var user = await usersService.GetByIdAsync(id, cancellationToken);
        var profile = await profilesService.GetProfileOrNullAsync(id, cancellationToken);
        var result = new AdminUserDetailResponseDto(
            user.Id,
            user.PublicId,
            user.Phone,
            user.IsActive,
            user.IsVerified,
            user.VerifiedAt,
            user.CreatedAt,
            user.LastActiveAt,
            user.Role,
            user.Permission,
            profile);

        return OkResponse(result);
    }

    [Authorize(Roles = "ADMIN", Policy = "permission:users:update")]
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType<ApiResponse<UserDetailResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<UserDetailResponseDto>>> UpdateStatus(
        int id,
        [FromBody] UpdateUserStatusRequestDto request,
        CancellationToken cancellationToken) =>
        OkResponse(await usersService.UpdateStatusAsync(id, request, cancellationToken));
}
