using LoLCoach.EventBus;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;

namespace LoLCoach.EventBus.RabbitMQ.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRabbitMQEventBus(
        this IServiceCollection services,
        string host,
        string username,
        string password)
    {
        services.AddMassTransit(x =>
        {
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(host, h =>
                {
                    h.Username(username);
                    h.Password(password);
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        services.AddScoped<IEventBus, RabbitMQEventBus>();

        return services;
    }
}