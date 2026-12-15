namespace DotNetSkeleton.Modules.MessagingModule.DTOs.Responses;

public sealed record BulkCreatedMessageResponseDto(
    int RecipientId,
    int ConversationId,
    int MessageId,
    string? Content,
    DateTimeOffset CreatedAt);
