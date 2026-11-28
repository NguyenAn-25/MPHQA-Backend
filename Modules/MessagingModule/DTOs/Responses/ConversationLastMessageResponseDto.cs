namespace DotNetSkeleton.Modules.MessagingModule.DTOs.Responses;

public sealed record ConversationLastMessageResponseDto(
    int Id,
    string? Content,
    int SenderId,
    DateTimeOffset CreatedAt);
