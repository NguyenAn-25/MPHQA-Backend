using DotNetSkeleton.Modules.AuthModule.Enums;

namespace DotNetSkeleton.Modules.AuthModule.DTOs.Responses;

public sealed record AdminUserListItemResponseDto(
    int Id,
    Guid PublicId,
    string Phone,
    UserRole Role,
    bool IsActive,
    bool IsVerified,
    DateTimeOffset? VerifiedAt,
    DateTimeOffset CreatedAt,
    AdminUserProfileResponseDto? Profile);
