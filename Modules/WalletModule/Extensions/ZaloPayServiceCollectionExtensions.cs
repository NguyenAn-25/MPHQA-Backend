using DotNetSkeleton.Modules.WalletModule.Configuration;
using DotNetSkeleton.Modules.WalletModule.Services;
using DotNetSkeleton.Modules.WalletModule.Services.Interfaces;

namespace DotNetSkeleton.Modules.WalletModule.Extensions;

public static class ZaloPayServiceCollectionExtensions
{
    public static IServiceCollection AddZaloPayService(
        this IServiceCollection services,
        Action<ZaloPayConfiguration>? configure = null)
    {
        var options = services.AddOptions<ZaloPayConfiguration>()
            .BindConfiguration(ZaloPayConfiguration.SectionName);
        if (configure is not null)
            options.Configure(configure);

        services.AddHttpClient<IZaloPayService, ZaloPayService>();
        services.AddScoped<IPaymentGatewayService>(provider => provider.GetRequiredService<IZaloPayService>());
        return services;
    }
}
