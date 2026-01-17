using Microsoft.Extensions.Caching.Memory;

namespace SharedBlocks.Shared.Cache
{
    public class InMemoryCache : IInMemoryCache
    {
        private readonly IMemoryCache _cache;

        public InMemoryCache(IMemoryCache cache)
        {
            _cache = cache;
        }

        public T? Get<T>(string key)
        {
            _cache.TryGetValue(key, out T? value);
            if (value != null) return value;
            return default;
        }

        public Task<bool> Remove(string key)
        {
            _cache.TryGetValue(key, out var values);
            if (values != null)
            {
                _cache.Remove(key);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<bool> Set<T>(string key, T value, InMemoryConfiguration configuration)
        {
            _cache.Set(key, value, new MemoryCacheEntryOptions
            {
                AbsoluteExpiration = DateTime.UtcNow.AddMinutes(configuration.absoluteMinutes),
                SlidingExpiration = TimeSpan.FromMinutes(configuration.slidingMinutes)
            });
            return Task.FromResult(true);
        }
    }
}