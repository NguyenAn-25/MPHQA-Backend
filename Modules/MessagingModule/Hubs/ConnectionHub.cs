using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using DotNetSkeleton.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DotNetSkeleton.Modules.MessagingModule.Hubs;

/// <summary>
/// Authenticated hub used to receive real-time conversation events.
/// </summary>
[Authorize]
public sealed class ConnectionHub : Hub
{
    private readonly ILogger<ConnectionHub> _logger;
    private readonly AppDbContext _dbContext;

    public ConnectionHub(ILogger<ConnectionHub> logger, AppDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? Context.UserIdentifier
            ?? "unknown";

        _logger.LogInformation(
            "SignalR hub {HubName}: user {UserId} connected with connection {ConnectionId} at {ConnectedAtUtc}",
            nameof(ConnectionHub),
            userId,
            Context.ConnectionId,
            DateTimeOffset.UtcNow);

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? Context.UserIdentifier
            ?? "unknown";

        if (exception is null)
        {
            _logger.LogInformation(
                "SignalR hub {HubName}: user {UserId} disconnected from connection {ConnectionId} at {DisconnectedAtUtc}",
                nameof(ConnectionHub),
                userId,
                Context.ConnectionId,
                DateTimeOffset.UtcNow);
        }
        else
        {
            _logger.LogWarning(
                exception,
                "SignalR hub {HubName}: user {UserId} disconnected from connection {ConnectionId} with an error",
                nameof(ConnectionHub),
                userId,
                Context.ConnectionId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public Task StartTyping(int conversationId) => SetTypingStatusAsync(conversationId, true);

    public Task StopTyping(int conversationId) => SetTypingStatusAsync(conversationId, false);

    private async Task SetTypingStatusAsync(int conversationId, bool isTyping)
    {
        if (!int.TryParse(Context.UserIdentifier, out var userId))
            throw new HubException("Không xác định được người dùng từ access token.");

        var participants = await _dbContext.Conversations
            .AsNoTracking()
            .Where(conversation => conversation.Id == conversationId)
            .Select(conversation => new { conversation.UserAId, conversation.UserBId })
            .SingleOrDefaultAsync(Context.ConnectionAborted);

        if (participants is null)
            throw new HubException("Không tìm thấy cuộc trò chuyện.");

        if (participants.UserAId != userId && participants.UserBId != userId)
            throw new HubException("Bạn không thuộc cuộc trò chuyện này.");

        var recipientId = participants.UserAId == userId
            ? participants.UserBId
            : participants.UserAId;
        var eventName = isTyping ? "UserStartedTyping" : "UserStoppedTyping";

        await Clients.User(recipientId.ToString()).SendAsync(
            eventName,
            new { conversationId, userId },
            Context.ConnectionAborted);

        _logger.LogInformation(
            "SignalR hub {HubName}: user {UserId} sent typing status {IsTyping} for conversation {ConversationId} to user {RecipientId}",
            nameof(ConnectionHub),
            userId,
            isTyping,
            conversationId,
            recipientId);
    }
}
