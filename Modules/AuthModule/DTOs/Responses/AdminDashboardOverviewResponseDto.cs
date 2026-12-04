namespace DotNetSkeleton.Modules.AuthModule.DTOs.Responses;

public sealed record AdminDashboardOverviewResponseDto(
    int TotalUsers,
    int VerifiedUsers,
    IReadOnlyDictionary<string, int> JobsByStatus,
    IReadOnlyDictionary<string, int> ApplicationsByStatus,
    int TotalReports,
    int PendingReports,
    int PendingVerificationRequests);
