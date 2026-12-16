using DotNetSkeleton.Modules.MessagingModule.Hubs;
using DotNetSkeleton.Modules.NotificationModule.Entities;
using DotNetSkeleton.Modules.NotificationModule.DTOs.Responses;
using DotNetSkeleton.Modules.NotificationModule.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace DotNetSkeleton.Modules.NotificationModule.Services;

public sealed class NotificationRealtimePublisher(IHubContext<ConnectionHub> hubContext)
    : INotificationRealtimePublisher
{
    public Task PublishAsync(NotificationEntity notification, CancellationToken cancellationToken)
    {
        var payload = new MyNotificationResponseDto(
            notification.Id,
            notification.Title,
            notification.Content,
            notification.CreatedAt,
            null);

        return Task.WhenAll(notification.Details
            .Select(detail => hubContext.Clients.User(detail.UserId.ToString())
                .SendAsync("ReceiveNotification", payload, cancellationToken)));
    }
}
