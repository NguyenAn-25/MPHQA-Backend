namespace DotNetSkeleton.Modules.AuthModule.DTOs.Responses;

public sealed record AdminUserProfileResponseDto(
    string Fullname,
    string? Avatar,
    string? Major,
    string? Gender,
    DateOnly? Birthdate,
    string? Address);
