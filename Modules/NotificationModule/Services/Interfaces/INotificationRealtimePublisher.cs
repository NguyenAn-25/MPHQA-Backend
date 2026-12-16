using DotNetSkeleton.Modules.NotificationModule.Entities;

namespace DotNetSkeleton.Modules.NotificationModule.Services.Interfaces;

public interface INotificationRealtimePublisher
{
    Task PublishAsync(NotificationEntity notification, CancellationToken cancellationToken);
}
