namespace DotNetSkeleton.Modules.MessagingModule.DTOs.Responses;

public sealed record ConversationPartnerResponseDto(
    int Id,
    Guid PublicId,
    string Fullname,
    string? Avatar);
