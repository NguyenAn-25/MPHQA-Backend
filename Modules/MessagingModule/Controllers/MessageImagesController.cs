using DotNetSkeleton.Modules.MessagingModule.DTOs.Requests;
using DotNetSkeleton.Modules.MessagingModule.DTOs.Responses;
using DotNetSkeleton.Modules.MessagingModule.Services.Interfaces;
using DotNetSkeleton.Shared.Api;
using DotNetSkeleton.Shared.Controllers;
using DotNetSkeleton.Shared.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotNetSkeleton.Modules.MessagingModule.Controllers;

[ApiController]
[Authorize(Roles = "USER")]
[Route("api/v1/messages")]
public sealed class MessageImagesController(IMessagingService messagingService) : ApiControllerBase
{
    [HttpPost("{messageId:int}/images")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MessageImageResponseDto>>>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<MessageImageResponseDto>>>> Create(
        int messageId,
        CreateMessageImagesRequestDto request,
        CancellationToken cancellationToken) =>
        CreatedResponse(await messagingService.CreateMessageImagesAsync(
            User.GetRequiredUserId(),
            messageId,
            request,
            cancellationToken));
}
