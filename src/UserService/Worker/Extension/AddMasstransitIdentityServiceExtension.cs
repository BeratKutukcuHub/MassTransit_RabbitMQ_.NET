using MassTransit;
using UserService.Worker.Consumers;

namespace UserService.Worker.Extension
{
    public static class AddMasstransitIdentityServiceExtension 
    {
        public static IServiceCollection AddMasstransitIdentityService(this IServiceCollection services, IConfigurationRoot root)
        {
            services.AddMassTransit(x =>
            {  
                x.AddConsumer<UserDeletedResponseHandler>();
                x.AddConsumer<UserHardDeletedFinishedHandler>();
                
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.UseMessageRetry(configure =>
                    {
                        configure.Immediate(2);
                        configure.Exponential(
                            3,
                            TimeSpan.FromSeconds(1),
                            TimeSpan.FromSeconds(5),
                            TimeSpan.FromSeconds(10)
                        );
                    });
                    cfg.Host(root["RABBITMQ_SERVICE_CONNECTION_STRING"]);
                    cfg.ConfigureEndpoints(context);
                });
            });
            return services;
        }
    }
}