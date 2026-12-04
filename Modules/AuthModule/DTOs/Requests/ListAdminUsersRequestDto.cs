using System.ComponentModel.DataAnnotations;
using DotNetSkeleton.Modules.AuthModule.Enums;
using DotNetSkeleton.Shared.Pagination;

namespace DotNetSkeleton.Modules.AuthModule.DTOs.Requests;

public sealed class ListAdminUsersRequestDto : OptionalPaginationRequestDto
{
    protected override int DefaultPageSize => 20;

    [MaxLength(100)]
    public string? Search { get; init; }

    public UserRole? Role { get; init; }

    public bool? IsActive { get; init; }

    public bool? IsVerified { get; init; }
}
