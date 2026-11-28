using System.ComponentModel.DataAnnotations;

namespace DotNetSkeleton.Modules.JobModule.DTOs.Requests;

public sealed record CreateWorkerJobFeedbackRequestDto
{
    [Range(1, 5)]
    public int Star { get; init; }

    [MaxLength(2000)]
    public string? Description { get; init; }

    [MaxLength(2048)]
    public string? Image { get; init; }
}
