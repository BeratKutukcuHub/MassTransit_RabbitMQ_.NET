namespace SharedBlocks.Shared.Queue
{
    public class Metadata
    {
        private int _version = 1;
        public int Version { get => _version; set => _version = value > 1 ? value : _version; }

        public Metadata(int version, int retryCount)
        {
            Version = version;
            RetryCount = retryCount;
        }

        private int _retryCount;
        public int RetryCount { get => _retryCount; set => _retryCount = value > 0 ? value : _retryCount; } 
    }

}