namespace SharedBlocks.Shared.Cache
{
    public record class InMemoryConfiguration(int absoluteMinutes, int slidingMinutes);
}