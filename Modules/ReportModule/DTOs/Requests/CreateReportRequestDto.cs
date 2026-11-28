using System.ComponentModel.DataAnnotations;
using DotNetSkeleton.Modules.ReportModule.Enums;

namespace DotNetSkeleton.Modules.ReportModule.DTOs.Requests;

public sealed class CreateReportRequestDto
{
    [Required]
    public ReportObjectType? ObjectType { get; init; }

    [Range(1, int.MaxValue)]
    public int ObjectId { get; init; }

    [Required]
    [MaxLength(255)]
    public string Title { get; init; } = string.Empty;

    [Required]
    public string Reason { get; init; } = string.Empty;

    public string? Image { get; init; }
}
