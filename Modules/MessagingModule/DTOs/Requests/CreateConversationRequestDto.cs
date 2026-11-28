using System.ComponentModel.DataAnnotations;

namespace DotNetSkeleton.Modules.MessagingModule.DTOs.Requests;

public sealed class CreateConversationRequestDto
{
    [Range(1, int.MaxValue)]
    public int UserBId { get; init; }
}
