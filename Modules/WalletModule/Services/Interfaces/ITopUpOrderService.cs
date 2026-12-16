using DotNetSkeleton.Modules.WalletModule.DTOs.Requests;
using DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

namespace DotNetSkeleton.Modules.WalletModule.Services.Interfaces;

public interface ITopUpOrderService
{
    Task<TopUpOrderCreatedResponseDto?> CreateAsync(int userId, CreateTopUpOrderRequestDto request,
        string ipAddress, CancellationToken cancellationToken);
    Task<TopUpOrderDetailResponseDto?> GetOrderAsync(string idOrCode, CancellationToken cancellationToken);
    Task<int?> GetOrderOwnerAsync(string idOrCode, CancellationToken cancellationToken);
}
