using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Steeltoe.Discovery.Client;

namespace eShop.Infrastructure.ServiceDiscovery;

public static class ServiceDiscoveryExtensions
{
    public static IServiceCollection AddServiceDiscovery(this IServiceCollection services)
    {
        services.AddDiscoveryClient();
        services.TryAddTransient<DiscoveryHttpClientHandler>();
        return services;
    }
}
