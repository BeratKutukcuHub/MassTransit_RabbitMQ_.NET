namespace SharedBlocks.Shared.Cache
{
    public interface IInMemoryCache
    {
        T? Get<T>(string key);
        Task<bool> Set<T>(string key, T value, InMemoryConfiguration configuration);
        Task<bool> Remove(string key);
    }
}