using System.Security.Claims;
using DotNetSkeleton.Modules.JobModule.DTOs.Responses;
using DotNetSkeleton.Modules.JobModule.Services.Interfaces;
using DotNetSkeleton.Shared.Api;
using DotNetSkeleton.Shared.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotNetSkeleton.Modules.JobModule.Controllers;

[ApiController]
[Route("api/v1/feedbacks")]
[Authorize]
public sealed class JobFeedbackController(IJobService jobService) : ApiControllerBase
{
    /// <summary>Lists feedback received and submitted by the current user, with average ratings.</summary>
    [HttpGet("me")]
    [ProducesResponseType<ApiResponse<MyJobFeedbackListResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<MyJobFeedbackListResponseDto>>> ListMyFeedback(
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return UnauthorizedResponse<MyJobFeedbackListResponseDto>();

        var result = await jobService.ListMyFeedbackAsync(userId, cancellationToken);
        return OkResponse(result);
    }
}
