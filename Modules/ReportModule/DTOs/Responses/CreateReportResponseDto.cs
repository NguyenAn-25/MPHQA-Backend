namespace DotNetSkeleton.Modules.ReportModule.DTOs.Responses;

public sealed record CreateReportResponseDto(
    int Id,
    string ObjectType,
    int ObjectId,
    string Title,
    string Reason,
    string? Image,
    string Status,
    int SenderId,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ProcessedAt);
