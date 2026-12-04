using System.ComponentModel.DataAnnotations;

namespace DotNetSkeleton.Modules.WalletModule.DTOs.Requests;

public sealed class AdminWalletRefundRequestDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int? CoinAmount { get; init; }

    [Required]
    [Range(1, int.MaxValue)]
    public int? ObjectId { get; init; }
}
