using DotNetSkeleton.Shared.Pagination;

namespace DotNetSkeleton.Modules.WalletModule.DTOs.Requests;

public sealed class GetAdminUserWalletRequestDto : OptionalPaginationRequestDto
{
    protected override int DefaultPageSize => 20;

    public new PaginationOptions GetPaginationOptions() => new(
        true,
        Page ?? 1,
        PageSize ?? DefaultPageSize);
}
