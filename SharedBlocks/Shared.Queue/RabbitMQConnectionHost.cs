using Microsoft.Extensions.Hosting;

namespace SharedBlocks.Shared.Queue
{
    public class RabbitMQConnectionHost : IHostedService
    {
        private readonly RabbitMqConnectionService _connectionService;

        public RabbitMQConnectionHost(RabbitMqConnectionService connectionService)
        {
            _connectionService = connectionService;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await _connectionService.InitializeAsync();
            await _connectionService.CreateChannelAsync();
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}