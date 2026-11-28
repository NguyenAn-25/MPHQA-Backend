namespace DotNetSkeleton.Modules.MessagingModule.DTOs.Responses;

public sealed record MessageResponseDto(
    int Id,
    string? Content,
    DateTimeOffset CreatedAt,
    int SenderId,
    int? ReplyToMessageId,
    IReadOnlyList<MessageImageSummaryResponseDto> Images);
