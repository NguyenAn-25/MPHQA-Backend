namespace DotNetSkeleton.Modules.MessagingModule.DTOs.Responses;

public sealed record PagedConversationsResponseDto(
    IReadOnlyList<ConversationSummaryResponseDto> Items,
    int Page,
    int PageSize,
    int TotalCount);
