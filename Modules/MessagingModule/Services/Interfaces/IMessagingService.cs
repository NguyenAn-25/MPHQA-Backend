using DotNetSkeleton.Modules.MessagingModule.DTOs.Requests;
using DotNetSkeleton.Modules.MessagingModule.DTOs.Responses;

namespace DotNetSkeleton.Modules.MessagingModule.Services.Interfaces;

public interface IMessagingService
{
    Task<ConversationResponseDto> CreateConversationAsync(
        int userAId,
        CreateConversationRequestDto request,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ConversationResponseDto>> CreateConversationsAsync(
        int userAId,
        CreateConversationsRequestDto request,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<BulkCreatedMessageResponseDto>> SendMessageToManyAsync(
        int senderId,
        SendMessageToManyRequestDto request,
        CancellationToken cancellationToken);

    Task<PagedConversationsResponseDto> ListConversationsAsync(
        int userId,
        ListConversationsRequestDto request,
        CancellationToken cancellationToken);

    Task<PagedMessagesResponseDto> ListMessagesAsync(
        int userId,
        int conversationId,
        ListMessagesRequestDto request,
        CancellationToken cancellationToken);

    Task<CreatedMessageResponseDto> CreateMessageAsync(
        int userId,
        int conversationId,
        CreateMessageRequestDto request,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<MessageImageResponseDto>> CreateMessageImagesAsync(
        int userId,
        int messageId,
        CreateMessageImagesRequestDto request,
        CancellationToken cancellationToken);
}
