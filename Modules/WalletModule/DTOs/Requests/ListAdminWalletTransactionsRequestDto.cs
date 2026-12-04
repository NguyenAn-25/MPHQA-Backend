using System.ComponentModel.DataAnnotations;
using DotNetSkeleton.Modules.WalletModule.Enums;
using DotNetSkeleton.Shared.Pagination;

namespace DotNetSkeleton.Modules.WalletModule.DTOs.Requests;

public sealed class ListAdminWalletTransactionsRequestDto : OptionalPaginationRequestDto, IValidatableObject
{
    protected override int DefaultPageSize => 20;

    public WalletTransactionType? Type { get; init; }

    [Range(1, int.MaxValue)]
    public int? UserId { get; init; }

    public DateTimeOffset? CreatedFrom { get; init; }

    public DateTimeOffset? CreatedTo { get; init; }

    public new PaginationOptions GetPaginationOptions() => new(
        true,
        Page ?? 1,
        PageSize ?? DefaultPageSize);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CreatedFrom is not null && CreatedTo is not null && CreatedFrom > CreatedTo)
        {
            yield return new ValidationResult(
                "createdFrom phải nhỏ hơn hoặc bằng createdTo.",
                [nameof(CreatedFrom), nameof(CreatedTo)]);
        }
    }
}
