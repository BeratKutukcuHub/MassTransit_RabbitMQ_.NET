using MailNotificationService.Worker.Consumers;
using MassTransit;

namespace MailNotificationService.Worker.Extension
{
    public static class MassTransitMailServiceExtension
    {
        public static IServiceCollection AddMassTransitMailService(this IServiceCollection _services, IConfigurationRoot root)
        {
            _services.AddMassTransit(x =>
            {
                x.AddConsumer<UserCreatedHandler>();
                x.AddConsumer<UserHardDeletedHandler>();
                x.AddConsumer<UserHardDeletedSentMailResponseHandler>();
                
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(root["RABBITMQ_SERVICE_CONNECTION_STRING"]);
                    
                    // Otomatik endpoint configuration - her consumer için unique queue
                    cfg.ConfigureEndpoints(context, new KebabCaseEndpointNameFormatter("mail", false));
                });
            });
            return _services;
        }
    }
}