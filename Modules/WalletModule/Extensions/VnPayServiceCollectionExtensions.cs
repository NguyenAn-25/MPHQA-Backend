using DotNetSkeleton.Modules.WalletModule.Configuration;
using DotNetSkeleton.Modules.WalletModule.Services;
using DotNetSkeleton.Modules.WalletModule.Services.Interfaces;

namespace DotNetSkeleton.Modules.WalletModule.Extensions;

public static class VnPayServiceCollectionExtensions
{
    public static IServiceCollection AddVnPayService(
        this IServiceCollection services,
        Action<VnPayConfiguration>? configure = null)
    {
        var options = services.AddOptions<VnPayConfiguration>()
            .BindConfiguration(VnPayConfiguration.SectionName);
        if (configure is not null)
            options.Configure(configure);

        services.AddScoped<IVnPayService, VnPayService>();
        services.AddScoped<IPaymentGatewayService>(provider => provider.GetRequiredService<IVnPayService>());
        return services;
    }
}
