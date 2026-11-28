using DotNetSkeleton.Modules.JobModule.Enums;

namespace DotNetSkeleton.Modules.JobModule.DTOs.Responses;

public sealed record JobFeedbackResponseDto(
    int Id,
    int JobId,
    int ReviewerId,
    int RevieweeId,
    int Star,
    string? Description,
    string? Image,
    DateTimeOffset FeedbackAt,
    JobStatus JobStatus);
