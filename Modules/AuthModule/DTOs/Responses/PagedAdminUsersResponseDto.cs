namespace DotNetSkeleton.Modules.AuthModule.DTOs.Responses;

public sealed record PagedAdminUsersResponseDto(
    IReadOnlyList<AdminUserListItemResponseDto> Items,
    int Page,
    int PageSize,
    int TotalCount);
