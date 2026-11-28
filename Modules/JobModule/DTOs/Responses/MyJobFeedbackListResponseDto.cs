namespace DotNetSkeleton.Modules.JobModule.DTOs.Responses;

public sealed record MyJobFeedbackListResponseDto(
    IReadOnlyList<JobFeedbackResponseDto> Received,
    decimal? ReceivedAverageStar,
    int ReceivedCount,
    IReadOnlyList<JobFeedbackResponseDto> Sent,
    decimal? SentAverageStar,
    int SentCount);
