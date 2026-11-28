namespace DotNetSkeleton.Modules.MessagingModule.DTOs.Responses;

public sealed record ConversationSummaryResponseDto(
    int Id,
    ConversationPartnerResponseDto Partner,
    ConversationLastMessageResponseDto? LastMessage);
