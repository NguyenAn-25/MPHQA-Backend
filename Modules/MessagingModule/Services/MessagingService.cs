using DotNetSkeleton.Modules.AuthModule.Exceptions;
using DotNetSkeleton.Modules.MessagingModule.Configuration;
using DotNetSkeleton.Modules.MessagingModule.DTOs.Requests;
using DotNetSkeleton.Modules.MessagingModule.DTOs.Responses;
using DotNetSkeleton.Modules.MessagingModule.Entities;
using DotNetSkeleton.Modules.MessagingModule.Exceptions;
using DotNetSkeleton.Modules.MessagingModule.Services.Interfaces;
using DotNetSkeleton.Shared.Extensions;
using DotNetSkeleton.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;

namespace DotNetSkeleton.Modules.MessagingModule.Services;

public sealed class MessagingService(
    AppDbContext context,
    IOptions<MessagingOptions> messagingOptions) : IMessagingService
{
    private readonly MessagingOptions _messagingOptions = messagingOptions.Value;

    public async Task<ConversationResponseDto> CreateConversationAsync(
        int userAId,
        CreateConversationRequestDto request,
        CancellationToken cancellationToken)
    {
        if (userAId == request.UserBId)
            throw new MessageRequestInvalidException("Không thể tạo cuộc trò chuyện với chính mình.");

        if (!await context.Users.AnyAsync(user => user.Id == userAId, cancellationToken))
            throw new AuthUserNotFoundException();

        if (!await context.Users.AnyAsync(user => user.Id == request.UserBId, cancellationToken))
            throw new AuthUserNotFoundException();

        var alreadyExists = await context.Conversations.AnyAsync(
            conversation =>
                (conversation.UserAId == userAId && conversation.UserBId == request.UserBId) ||
                (conversation.UserAId == request.UserBId && conversation.UserBId == userAId),
            cancellationToken);
        if (alreadyExists)
            throw new ConversationAlreadyExistsException();

        var conversation = new ConversationEntity
        {
            UserAId = userAId,
            UserBId = request.UserBId
        };
        context.Conversations.Add(conversation);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: "IX_conversations_unique_pair"
            })
        {
            throw new ConversationAlreadyExistsException();
        }

        return new ConversationResponseDto(conversation.Id, conversation.UserAId, conversation.UserBId);
    }

    public async Task<PagedConversationsResponseDto> ListConversationsAsync(
        int userId,
        ListConversationsRequestDto request,
        CancellationToken cancellationToken)
    {
        var page = request.Page ?? 1;
        var pageSize = request.PageSize ?? 10;
        var conversationQuery = context.Conversations
            .AsNoTracking()
            .Where(conversation => conversation.UserAId == userId || conversation.UserBId == userId);
        var totalCount = await conversationQuery.CountAsync(cancellationToken);
        var offset = ((long)page - 1) * pageSize;
        if (offset > int.MaxValue)
            return new PagedConversationsResponseDto([], page, pageSize, totalCount);

        var rows = await conversationQuery
            .Select(conversation => new
            {
                conversation.Id,
                PartnerId = conversation.UserAId == userId ? conversation.UserBId : conversation.UserAId,
                LastMessageId = conversation.Messages
                    .OrderByDescending(message => message.CreatedAt)
                    .ThenByDescending(message => message.Id)
                    .Select(message => (int?)message.Id)
                    .FirstOrDefault(),
                LastMessageCreatedAt = conversation.Messages
                    .OrderByDescending(message => message.CreatedAt)
                    .ThenByDescending(message => message.Id)
                    .Select(message => (DateTimeOffset?)message.CreatedAt)
                    .FirstOrDefault()
            })
            .OrderByDescending(row => row.LastMessageCreatedAt.HasValue)
            .ThenByDescending(row => row.LastMessageCreatedAt)
            .ThenByDescending(row => row.Id)
            .Skip((int)offset)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var partnerIds = rows.Select(row => row.PartnerId).Distinct().ToArray();
        var partners = await context.Users
            .AsNoTracking()
            .Where(user => partnerIds.Contains(user.Id))
            .Select(user => new { user.Id, user.PublicId })
            .ToDictionaryAsync(user => user.Id, cancellationToken);
        var profiles = await context.Profiles
            .AsNoTracking()
            .Where(profile => partnerIds.Contains(profile.UserId))
            .ToDictionaryAsync(
                profile => profile.UserId,
                profile => new { profile.Fullname, profile.Avatar },
                cancellationToken);
        var lastMessageIds = rows
            .Where(row => row.LastMessageId.HasValue)
            .Select(row => row.LastMessageId!.Value)
            .ToArray();
        var lastMessages = await context.Messages
            .AsNoTracking()
            .Where(message => lastMessageIds.Contains(message.Id))
            .Select(message => new ConversationLastMessageResponseDto(
                message.Id,
                message.Content,
                message.SenderId,
                message.CreatedAt))
            .ToDictionaryAsync(message => message.Id, cancellationToken);

        var items = rows.Select(row =>
        {
            partners.TryGetValue(row.PartnerId, out var partner);
            profiles.TryGetValue(row.PartnerId, out var profile);
            ConversationLastMessageResponseDto? lastMessage = null;
            if (row.LastMessageId is { } lastMessageId)
                lastMessages.TryGetValue(lastMessageId, out lastMessage);

            return new ConversationSummaryResponseDto(
                row.Id,
                new ConversationPartnerResponseDto(
                    row.PartnerId,
                    partner?.PublicId ?? Guid.Empty,
                    profile?.Fullname ?? string.Empty,
                    profile?.Avatar),
                lastMessage);
        }).ToArray();

        return new PagedConversationsResponseDto(items, page, pageSize, totalCount);
    }

    public async Task<PagedMessagesResponseDto> ListMessagesAsync(
        int userId,
        int conversationId,
        ListMessagesRequestDto request,
        CancellationToken cancellationToken)
    {
        await EnsureConversationParticipantAsync(userId, conversationId, cancellationToken);

        var query = context.Messages
            .AsNoTracking()
            .Where(message => message.ConversationId == conversationId);
        if (request.Cursor is { } cursor)
            query = query.Where(message => message.Id < cursor);

        var messages = await query
            .Include(message => message.Images)
            .OrderByDescending(message => message.Id)
            .Take(request.Limit + 1)
            .ToListAsync(cancellationToken);

        var hasMore = messages.Count > request.Limit;
        if (hasMore)
            messages.RemoveAt(request.Limit);

        int? nextCursor = hasMore && messages.Count > 0 ? messages[^1].Id : null;
        messages.Reverse();

        var items = messages.Select(message => new MessageResponseDto(
            message.Id,
            message.Content,
            message.CreatedAt,
            message.SenderId,
            message.ReplyToMessageId,
            message.Images
                .OrderBy(image => image.Id)
                .Select(image => new MessageImageSummaryResponseDto(image.Id, image.Image))
                .ToArray())).ToArray();

        return new PagedMessagesResponseDto(items, nextCursor);
    }

    public async Task<CreatedMessageResponseDto> CreateMessageAsync(
        int userId,
        int conversationId,
        CreateMessageRequestDto request,
        CancellationToken cancellationToken)
    {
        await EnsureConversationParticipantAsync(userId, conversationId, cancellationToken);

        if (request.ReplyToMessageId is { } replyToMessageId &&
            !await context.Messages.AnyAsync(
                message => message.Id == replyToMessageId && message.ConversationId == conversationId,
                cancellationToken))
        {
            throw new MessageNotFoundException();
        }

        var message = new MessageEntity
        {
            ConversationId = conversationId,
            SenderId = userId,
            Content = request.Content.NormalizeOptionalText(),
            ReplyToMessageId = request.ReplyToMessageId,
            CreatedAt = DateTimeOffset.UtcNow
        };
        context.Messages.Add(message);
        await context.SaveChangesAsync(cancellationToken);

        return new CreatedMessageResponseDto(
            message.Id,
            message.ConversationId,
            message.SenderId,
            message.Content,
            message.ReplyToMessageId,
            message.CreatedAt);
    }

    public async Task<IReadOnlyList<MessageImageResponseDto>> CreateMessageImagesAsync(
        int userId,
        int messageId,
        CreateMessageImagesRequestDto request,
        CancellationToken cancellationToken)
    {
        if (request.Images is null || request.Images.Count == 0)
            throw new MessageRequestInvalidException("Danh sách hình ảnh phải có ít nhất một đường dẫn.");

        if (request.Images.Count > _messagingOptions.MaxImagesPerRequest)
        {
            throw new MessageRequestInvalidException(
                $"Mỗi lần gửi tối đa {_messagingOptions.MaxImagesPerRequest} hình ảnh.");
        }

        var imagePaths = request.Images
            .Select(image => image?.Trim())
            .ToArray();
        if (imagePaths.Any(string.IsNullOrWhiteSpace))
            throw new MessageRequestInvalidException("Mỗi đường dẫn hình ảnh phải có giá trị.");

        var message = await context.Messages
            .AsNoTracking()
            .Where(item => item.Id == messageId)
            .Select(item => new
            {
                item.Id,
                item.SenderId,
                item.ConversationId,
                item.Conversation.UserAId,
                item.Conversation.UserBId
            })
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new MessageNotFoundException();

        if (message.UserAId != userId && message.UserBId != userId)
            throw new ConversationForbiddenException();
        if (message.SenderId != userId)
            throw new ConversationForbiddenException();

        var images = imagePaths
            .Select(imagePath => new MessageImageEntity
            {
                MessageId = message.Id,
                Image = imagePath!
            })
            .ToArray();
        context.MessageImages.AddRange(images);
        await context.SaveChangesAsync(cancellationToken);

        return images
            .Select(image => new MessageImageResponseDto(image.Id, image.MessageId, image.Image))
            .ToArray();
    }

    private async Task EnsureConversationParticipantAsync(
        int userId,
        int conversationId,
        CancellationToken cancellationToken)
    {
        var conversation = await context.Conversations
            .AsNoTracking()
            .Where(item => item.Id == conversationId)
            .Select(item => new { item.UserAId, item.UserBId })
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new ConversationNotFoundException();

        if (conversation.UserAId != userId && conversation.UserBId != userId)
            throw new ConversationForbiddenException();
    }
}
