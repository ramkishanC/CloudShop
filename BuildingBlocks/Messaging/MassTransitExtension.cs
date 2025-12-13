using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace BuildingBlocks.Messaging
{
    public static class MassTransitExtension
    {
        public static IServiceCollection AddMessageBus(this IServiceCollection services, IConfiguration configuration, Assembly? assembly = null)
        {
            services.AddMassTransit(x =>
            {
                //if we pass assembly, register its consumers automatically
                if (assembly != null)
                {
                    x.SetKebabCaseEndpointNameFormatter();
                    x.AddConsumers(assembly);
                }

                //connect to RabbitMQ (running in docker)
                x.UsingRabbitMq((context, cfg) =>
                {
                    var host = configuration["EventBusSettings:HostAddress"] ?? "localhost";
                    cfg.Host(host, "/", h => {
                        h.Username("guest");
                        h.Password("guest");
                    });
                    cfg.ConfigureEndpoints(context);

                });

            });

            return services;
        }
    }
}
