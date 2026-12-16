using DotNetSkeleton.Modules.WalletModule.DTOs.Responses;
using DotNetSkeleton.Modules.WalletModule.Enums;

namespace DotNetSkeleton.Modules.WalletModule.Services.Interfaces;

public interface IWalletService
{
    Task<WalletResponseDto?> GetWalletAsync(int userId, CancellationToken cancellationToken);
    Task<PagedWalletTransactionsResponseDto> GetTransactionsAsync(int userId, int page, int pageSize,
        WalletTransactionType? type, CancellationToken cancellationToken);
}
