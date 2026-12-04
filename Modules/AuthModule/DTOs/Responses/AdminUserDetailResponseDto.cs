using DotNetSkeleton.Modules.ProfileModule.DTOs.Responses;
using DotNetSkeleton.Modules.AuthModule.Enums;

namespace DotNetSkeleton.Modules.AuthModule.DTOs.Responses;

public sealed record AdminUserDetailResponseDto(
    int Id,
    Guid PublicId,
    string Phone,
    bool IsActive,
    bool IsVerified,
    DateTimeOffset? VerifiedAt,
    DateTimeOffset CreatedAt,
    DateTimeOffset? LastActiveAt,
    UserRole Role,
    UserPermissionDetailResponseDto? Permission,
    ProfileResponseDto? Profile);
