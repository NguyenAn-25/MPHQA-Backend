using System.ComponentModel.DataAnnotations;

namespace DotNetSkeleton.Modules.MessagingModule.DTOs.Requests;

public sealed class CreateMessageRequestDto
{
    public string? Content { get; init; }

    [Range(1, int.MaxValue)]
    public int? ReplyToMessageId { get; init; }
}
