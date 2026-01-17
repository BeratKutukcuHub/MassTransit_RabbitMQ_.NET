using AuditService.Worker.Consumers;
using MassTransit;

namespace AuditService.Worker.Extension
{
    public static class MassTransitExtensionWorker
    {
        public static IServiceCollection AddMassTransitConsumeService(this IServiceCollection services, IConfigurationRoot root)
        {
            services.AddMassTransit(x =>
            {
                x.AddConsumer<UserCreatedHandler>();
                x.AddConsumer<UserViewedHandler>();
                x.AddConsumer<UserHardDeletedHandler>();
                
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(root["RABBITMQ_SERVICE_CONNECTION_STRING"]);
                    
                    cfg.ConfigureEndpoints(context, new KebabCaseEndpointNameFormatter("audit", false));
                });
            });
            return services;
        }
    }
}