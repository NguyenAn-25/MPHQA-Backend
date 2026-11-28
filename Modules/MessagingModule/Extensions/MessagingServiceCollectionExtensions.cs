using DotNetSkeleton.Modules.MessagingModule.Configuration;
using DotNetSkeleton.Modules.MessagingModule.Services;
using DotNetSkeleton.Modules.MessagingModule.Services.Interfaces;

namespace DotNetSkeleton.Modules.MessagingModule.Extensions;

public static class MessagingServiceCollectionExtensions
{
    public static IServiceCollection AddMessagingModule(this IServiceCollection services)
    {
        services.AddOptions<MessagingOptions>()
            .BindConfiguration(MessagingOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddScoped<IMessagingService, MessagingService>();
        return services;
    }
}
