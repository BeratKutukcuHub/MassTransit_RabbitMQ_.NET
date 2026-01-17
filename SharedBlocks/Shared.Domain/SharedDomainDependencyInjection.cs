using Microsoft.Extensions.DependencyInjection;

namespace SharedBlocks.Shared.Domain
{
    public static class SharedDomainDependencyInjection
    {
        public static IServiceCollection AddSharedDomain(this IServiceCollection services)
        {
            // EventHandlerDispatcher'ı Scoped olarak kaydet
            services.AddScoped<IEventHandlerDispatcher, EventHandlerDispatcher>();
            return services;
        }
    }
}