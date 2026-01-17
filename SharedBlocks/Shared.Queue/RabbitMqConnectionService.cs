using RabbitMQ.Client;

namespace SharedBlocks.Shared.Queue
{
    public class RabbitMqConnectionService
    {
    private readonly IConnectionFactory _factory;
    private IConnection Connection { get; set; }
    public IChannel Channel { get; private set; }

    public RabbitMqConnectionService(IConnectionFactory factory)
    {
        _factory = factory;
    }
        public async Task InitializeAsync() => Connection = await _factory.CreateConnectionAsync();
        public async Task<IChannel> CreateChannelAsync() => Channel = await Connection.CreateChannelAsync();
    }
}