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
[Route("api/v1/conversations")]
public sealed class ConversationsController(IMessagingService messagingService) : ApiControllerBase
{
    [HttpPost]
    [ProducesResponseType<ApiResponse<ConversationResponseDto>>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<ConversationResponseDto>>> Create(
        CreateConversationRequestDto request,
        CancellationToken cancellationToken) =>
        CreatedResponse(await messagingService.CreateConversationAsync(
            User.GetRequiredUserId(),
            request,
            cancellationToken));

    [HttpPost("bulk")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConversationResponseDto>>>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ConversationResponseDto>>>> CreateMany(
        CreateConversationsRequestDto request,
        CancellationToken cancellationToken) =>
        CreatedResponse(await messagingService.CreateConversationsAsync(
            User.GetRequiredUserId(), request, cancellationToken));

    [HttpPost("messages/bulk")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BulkCreatedMessageResponseDto>>>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<BulkCreatedMessageResponseDto>>>> SendMessageToMany(
        SendMessageToManyRequestDto request,
        CancellationToken cancellationToken) =>
        CreatedResponse(await messagingService.SendMessageToManyAsync(
            User.GetRequiredUserId(), request, cancellationToken));

    [HttpGet("me")]
    [ProducesResponseType<ApiResponse<PagedConversationsResponseDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedConversationsResponseDto>>> ListMine(
        [FromQuery] ListConversationsRequestDto request,
        CancellationToken cancellationToken) =>
        OkResponse(await messagingService.ListConversationsAsync(
            User.GetRequiredUserId(),
            request,
            cancellationToken));

    [HttpGet("{id:int}/messages")]
    [ProducesResponseType<ApiResponse<PagedMessagesResponseDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedMessagesResponseDto>>> ListMessages(
        int id,
        [FromQuery] ListMessagesRequestDto request,
        CancellationToken cancellationToken) =>
        OkResponse(await messagingService.ListMessagesAsync(
            User.GetRequiredUserId(),
            id,
            request,
            cancellationToken));

    [HttpPost("{id:int}/messages")]
    [ProducesResponseType<ApiResponse<CreatedMessageResponseDto>>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<CreatedMessageResponseDto>>> CreateMessage(
        int id,
        CreateMessageRequestDto request,
        CancellationToken cancellationToken) =>
        CreatedResponse(await messagingService.CreateMessageAsync(
            User.GetRequiredUserId(),
            id,
            request,
            cancellationToken));
}
