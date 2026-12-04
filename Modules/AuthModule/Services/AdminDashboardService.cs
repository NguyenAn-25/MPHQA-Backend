using DotNetSkeleton.Modules.AuthModule.DTOs.Responses;
using DotNetSkeleton.Modules.AuthModule.Enums;
using DotNetSkeleton.Modules.AuthModule.Services.Interfaces;
using DotNetSkeleton.Modules.JobModule.Enums;
using DotNetSkeleton.Modules.ProfileModule.Enums;
using DotNetSkeleton.Modules.ReportModule.Enums;
using DotNetSkeleton.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DotNetSkeleton.Modules.AuthModule.Services;

public sealed class AdminDashboardService(AppDbContext context) : IAdminDashboardService
{
    public async Task<AdminDashboardOverviewResponseDto> GetOverviewAsync(
        CancellationToken cancellationToken)
    {
        var users = context.Users.Where(user => user.Role == UserRole.User);
        var totalUsers = await users.CountAsync(cancellationToken);
        var verifiedUsers = await users.CountAsync(user => user.IsVerified, cancellationToken);

        var jobCounts = await context.Jobs
            .GroupBy(job => job.Status)
            .Select(group => new { Status = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.Status, item => item.Count, cancellationToken);

        var applicationCounts = await context.Applications
            .GroupBy(application => application.Status)
            .Select(group => new { Status = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.Status, item => item.Count, cancellationToken);

        var reportsByStatus = await context.Reports
            .GroupBy(report => report.Status)
            .Select(group => new { Status = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.Status, item => item.Count, cancellationToken);

        var pendingVerificationRequests = await context.VerificationRequests
            .CountAsync(request => request.Status == VerificationRequestStatus.Pending, cancellationToken);

        return new AdminDashboardOverviewResponseDto(
            totalUsers,
            verifiedUsers,
            Enum.GetValues<JobStatus>().ToDictionary(
                status => ToApiStatus(status),
                status => jobCounts.GetValueOrDefault(status)),
            Enum.GetValues<ApplicationStatus>().ToDictionary(
                status => ToApiStatus(status),
                status => applicationCounts.GetValueOrDefault(status)),
            reportsByStatus.Values.Sum(),
            reportsByStatus.GetValueOrDefault(ReportStatus.Pending),
            pendingVerificationRequests);
    }

    private static string ToApiStatus<TStatus>(TStatus status) where TStatus : Enum =>
        status.ToString() switch
        {
            "NoShow" => "NO_SHOW",
            var value => value.ToUpperInvariant()
        };
}
