namespace DotNetSkeleton.Modules.NotificationModule.DTOs.Responses;

public sealed record MyNotificationResponseDto(
    int Id,
    string Title,
    string Content,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ReadAt);
