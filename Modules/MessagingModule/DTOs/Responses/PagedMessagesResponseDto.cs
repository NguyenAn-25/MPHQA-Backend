namespace DotNetSkeleton.Modules.MessagingModule.DTOs.Responses;

public sealed record PagedMessagesResponseDto(
    IReadOnlyList<MessageResponseDto> Items,
    int? NextCursor);
