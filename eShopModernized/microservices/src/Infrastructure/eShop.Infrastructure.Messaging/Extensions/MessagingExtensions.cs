using MassTransit;
using Microsoft.Extensions.DependencyInjection;

namespace eShop.Infrastructure.Messaging;

public static class MessagingExtensions
{
    public static IServiceCollection AddMessaging(this IServiceCollection services, Action<IBusFactoryConfigurator>? configure = null)
    {
        services.AddMassTransit(x =>
        {
            x.AddConsumers(typeof(MessagingExtensions).Assembly);
            
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host("rabbitmq", h =>
                {
                    h.Username("admin");
                    h.Password("admin");
                });
                
                cfg.ConfigureEndpoints(context);
                configure?.Invoke(cfg);
            });
        });

        services.AddMassTransitHostedService();
        return services;
    }
}
