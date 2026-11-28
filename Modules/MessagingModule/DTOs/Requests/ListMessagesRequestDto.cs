using System.ComponentModel.DataAnnotations;

namespace DotNetSkeleton.Modules.MessagingModule.DTOs.Requests;

public sealed class ListMessagesRequestDto
{
    [Range(1, int.MaxValue)]
    public int? Cursor { get; init; }

    [Range(1, 100)]
    public int Limit { get; init; } = 20;
}
