using System.ComponentModel.DataAnnotations;

namespace DotNetSkeleton.Modules.MessagingModule.DTOs.Requests;

public sealed class ListConversationsRequestDto
{
    [Range(1, int.MaxValue)]
    public int? Page { get; init; }

    [Range(1, 100)]
    public int? PageSize { get; init; }
}
