using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;

namespace SharedBlocks.Shared.Cache
{
    public static class SharedCacheDependencyInjection
    {
        public static IServiceCollection AddSharedCache(this IServiceCollection services)
        {
            services.AddSingleton(typeof(IInMemoryCache), typeof(InMemoryCache));
            return services;
        }
    }  
}