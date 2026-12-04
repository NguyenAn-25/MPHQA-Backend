using DotNetSkeleton.Modules.AuthModule.DTOs.Responses;

namespace DotNetSkeleton.Modules.AuthModule.Services.Interfaces;

public interface IAdminDashboardService
{
    Task<AdminDashboardOverviewResponseDto> GetOverviewAsync(CancellationToken cancellationToken);
}
