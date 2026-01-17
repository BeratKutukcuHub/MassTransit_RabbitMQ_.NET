using MassTransit;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using SharedBlocks.Shared.Queue.MassTransit;

namespace SharedBlocks.Shared.Queue
{
    public static class SharedQueueDependencyInjection
    {
        public static IServiceCollection AddSharedQueue(this IServiceCollection services,
        string connectionString)
        {
            services.AddSingleton<IConnectionFactory>(x =>
            {
                var factory = new ConnectionFactory()
                {
                    Uri = new Uri(connectionString),
                };
                return factory;
            });
            
            services.AddSingleton<RabbitMqConnectionService>();
            services.AddSingleton<RabbitMQConnectionHost>();
            services.AddHostedService<RabbitMQConnectionHost>();
            services.AddSingleton<IRabbitMQClient, RabbitMQClient>();
            services.AddScoped<IEnterpriseServiceBus, EnterpriseServiceBus>();
            HttpContextAccesorStatic.Accesor = services.BuildServiceProvider().GetRequiredService<IHttpContextAccessor>();
            
            return services;
        }
    }    
}