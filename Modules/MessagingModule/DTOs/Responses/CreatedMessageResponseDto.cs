namespace DotNetSkeleton.Modules.MessagingModule.DTOs.Responses;

public sealed record CreatedMessageResponseDto(
    int Id,
    int ConversationId,
    int SenderId,
    string? Content,
    int? ReplyToMessageId,
    DateTimeOffset CreatedAt);
