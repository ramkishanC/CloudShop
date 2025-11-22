using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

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
                    cfg.Host("localhost", "/", h =>
                    {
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
