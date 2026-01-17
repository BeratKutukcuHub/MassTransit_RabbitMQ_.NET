using System.Text.Json;
using System.Xml;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace SharedBlocks.Shared.Queue
{
    public class RabbitMQClient : IRabbitMQClient
    {
        private readonly RabbitMqConnectionService _connectionService;

        public RabbitMQClient(RabbitMqConnectionService connectionService)
        {
            _connectionService = connectionService;
        }
        public async Task PublishMessage()
        {
            // Exchange ona bağlı olan kuyruklarn merkezi noktasıdır.
            // Exchange ile kuyrukların bağlanmasına bind etmek denir.
            await _connectionService.Channel.QueueBindAsync("queue", "exchange", "routingkey");
            // Direct Exchange
            await _connectionService.Channel.BasicPublishAsync("exchange", "routingkey", null);
            // Fanout Exchange
            await _connectionService.Channel.BasicPublishAsync("exchange", "", null);
            // Topic Exchange red.green.blue exchangesine bağlı kuyruklarımız şu şekilde 
            // ** red.blue ** => mesaj bu kuyruğa gelmeyecektir.
            // red ** **      => buraya gelecektir.
            // ** green.blue  => buraya gelecektir.
            byte[] body = JsonSerializer.SerializeToUtf8Bytes(new
            {
                Name = "Kemal",
                SurName = "Sakar"
            });
            // Exchange Oluşturma. Exchange => Route => Queue şeklindedir.
            // Exchange merkezdir. Queue'lara ip ile bağlıdır bu ip de Route'dır.
            // Exchange Queue'ye giden yolu bilmelidir (Route).
            // Route Queue'yi bilmelidir.
            // Direkt Exchange'de Queue ile Route aynıdır çünkü 1'1 iliskisi vardır.
            // Fanout Exchange'de kendisindeki tüm ipleri kullanır.Route'un bir önemi 
            // yoktur bağlı tüm Queue'lara mesaj gider 1'N ilişkisi.

            // Direct Exchange'de Route == Queue'dir çünkü 1-1 çalışır.
            // Publish ederken verilen Routekey'e karşılık Consume Queue adı aynı olmalıdır o Consumelar mesajı alır.

            // Fanaout Exchange'de Route önemsizdir. 1-N ilişkisi vardır o Exchange'e bağlı tüm Consumerlar mesajı alır.
            await _connectionService.Channel.ExchangeDeclareAsync(
                "TheNewExchange",
                ExchangeType.Direct.ToString(),
                durable: true,
                autoDelete: false,
                arguments: null
            );
            // Bu yeni bir kuyruk oluşturmaktır varsa onu kullanır.
            await _connectionService.Channel.QueueDeclareAsync(
                "TheNewQueue",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );
            await _connectionService.Channel.BasicPublishAsync(
                exchange: "TheNewExchange",
                routingKey: "TheNewQueue",
                body: body);
            // Exchange'e Queue'yu ve Queue yolunu belirterek bağlamak.
            await _connectionService.Channel.QueueBindAsync("TheNewQueue", "TheNewExchange", "TheNewQueue");
            AsyncEventingBasicConsumer consumer = new AsyncEventingBasicConsumer(_connectionService.Channel);
            await _connectionService.Channel.BasicConsumeAsync("TheNewQueue", autoAck: true, consumer: consumer);
        }
        public async Task PublishMessage<T>(EventEnlope<T> message,
        string queueName,
        string exchangeName = null)
        {
            await _connectionService.Channel.BasicPublishAsync(
                exchangeName,
                routingKey: queueName,
                JsonSerializer.SerializeToUtf8Bytes(message)
            );
        }
        public async Task MessageDeclareAsync(string queue, bool durable, bool exclusive, bool autoDelete)
        {
            await _connectionService.Channel.QueueDeclareAsync(
                queue: queue,
                durable: durable,
                exclusive: exclusive,
                autoDelete: autoDelete,
                arguments: null
            );
        }
        public async Task ConsumeMessage<T>(Func<object, BasicDeliverEventArgs, Task> method,
        string queue = "")
        {
            AsyncEventingBasicConsumer consumer = new AsyncEventingBasicConsumer(_connectionService.Channel);
            await _connectionService.Channel.BasicConsumeAsync(
                queue: queue,
                autoAck: true,
                consumer: consumer
            );
            consumer.ReceivedAsync += async (model, ea) =>
            {
                await method(model, ea);
            };
        }
        public enum ExchangeType
        {
            Direct,
            Fanout,
            Topic
        }
        // Durable : Bir restart durumunda yapının korunmasını sağlar. Yani Exchange ve Queue yapılanması korunur.
        // AutoDelete : Bu nesne son consumer bağlantısı koptuğunda otomatik silinsin mi?
        // Arguments : Queue retry / DLQ mekanizması tamamen arguments ile kurulur.
        public async Task ExchangeAsync(
        string exchangeName,
        ExchangeType exchangeType,
        bool durable = false,
        bool autoDelete = false,
        Dictionary<string, object?>? arguments = null
        )
        {
            await _connectionService.Channel.ExchangeDeclareAsync(
                exchangeName,
                exchangeType.ToString(),
                durable: durable,
                autoDelete: autoDelete,
                arguments: arguments
            );
        }
        // DeliveryTag : Bu channel üzerindeki mesajın benzersiz sıra numarasıdır. Consume olurkern elde edilir.
        // Multiple : Bu deliveryTag’e kadar olan tüm mesajları kapsasın mı?
        // AutoAck : Bu mesaj otomatik olarak onaylanacak mı? RabbitMQ'nun standart yaklaşımını egale etmek icin false olmalıdır.
        public async Task AcknowledgeAsync(
        ulong deliveryTag,
        bool multiple)
        {
            AsyncEventingBasicConsumer consumer = new AsyncEventingBasicConsumer(_connectionService.Channel);
            await _connectionService.Channel.BasicConsumeAsync(
                "TheNewQueue",
                autoAck: false, // Bu ayar false verilmezse BasicAckAsync işleminin bir anlamı kalmaz.
                consumer: consumer
                );

            consumer.ReceivedAsync += async (model, ea) =>
            {
                // Burada, her Queue için oluşturulan Unique deliveryTag'i kullanarak mesajı onaylayabilirsiniz.
                await _connectionService.Channel.BasicAckAsync(ea.DeliveryTag, multiple);
                // Requeue : Bu mesajı tekrar Queue'ye koyulacak mı?
                await _connectionService.Channel.BasicNackAsync(ea.DeliveryTag, false, true);
                // Burada, bu kuyruktan gelen mesajı redddeyebilirsiniz.
                await _connectionService.Channel.BasicRejectAsync(ea.DeliveryTag, false);
            };

        }
        // Kuyruğun kalıcı hale gelebilmesi için küçük bir konfigurasyon gerektirir.
        // Amaç kuyruklardaki mesajları kalıcı hale getirmek ve veri kaybını önlemektir.
        // Mandatory : Bu mesaj en az bir queue’ya route edilemezse, bana geri bildir.
        public async Task MessageDurabilityPublisher()
        {
            var body = JsonSerializer.SerializeToUtf8Bytes(new { Ahmet = "Konanç" });
            // Persistance bir db gibi davranır Queue içeriğini tutar ve Publish ederken verilmek zorundadır.
            BasicProperties properties = new BasicProperties();
            properties.Persistent = true;
            await _connectionService.Channel.BasicPublishAsync(
                "TheNewExchange",
                "TheNewQueue",
                mandatory: true,
                basicProperties: properties,
                body: body
            );
        }
        // Direct Exchange 
        public async Task DirectExchangePublishAsync()
        {
            await _connectionService.Channel.ExchangeDeclareAsync(
                "TheNewExchange.Direct",
                ExchangeType.Direct.ToString(),
                durable: true,
                autoDelete: false,
                arguments: null
            );
            var body = JsonSerializer.SerializeToUtf8Bytes(new { Direct = "Direct.Exchange" });
            await _connectionService.Channel.BasicPublishAsync("TheNewExchange.Direct", "TheNewQueue.Direct", body: body);
        }
        public async Task DirectExchangeConsumerAsync()
        {
            await _connectionService.Channel.ExchangeDeclareAsync(
                "TheNewExchange.Direct",
                ExchangeType.Direct.ToString(),
                durable: true,
                autoDelete: false,
                arguments: null
            );
            string queueName = (await _connectionService.Channel.QueueDeclareAsync(
                queue: "TheNewQueue.Direct",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null)).QueueName;

            await _connectionService.Channel.QueueBindAsync(
            queue: queueName,
            exchange: "TheNewExchange.Direct",
            routingKey: "TheNewQueue.Direct");

            AsyncEventingBasicConsumer consumer = new AsyncEventingBasicConsumer(_connectionService.Channel);
            await _connectionService.Channel.BasicConsumeAsync(
                queue: queueName,
                autoAck: false,
                consumer: consumer
            );
            consumer.ReceivedAsync += async (model, ea) =>
            {
                var message = JsonSerializer.Serialize(ea.Body.ToArray());
                Console.WriteLine(message);
                await _connectionService.Channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
            };
        }
        // Fanout Exchange
        public async Task FanoutExchangePublishAsync()
        {
            await _connectionService.Channel.ExchangeDeclareAsync(
                "TheNewExchange.Fanout",
                ExchangeType.Fanout.ToString(),
                durable: true,
                autoDelete: false,
                arguments: null
            );
            var body = JsonSerializer.SerializeToUtf8Bytes(new { Fanout = "Fanout.Exchange" });
            await _connectionService.Channel.BasicPublishAsync("TheNewExchange.Fanout", string.Empty, body: body);
        }
        public async Task FanoutExchangeConsumerAsync()
        {
            await _connectionService.Channel.ExchangeDeclareAsync(
                "TheNewExchange.Fanout",
                ExchangeType.Fanout.ToString(),
                durable: true,
                autoDelete: false,
                arguments: null
            );
            string queueName = (await _connectionService.Channel.QueueDeclareAsync(
                queue: "TheNewQueue.Fanout",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null)).QueueName;

            await _connectionService.Channel.QueueBindAsync(
            queue: queueName,
            exchange: "TheNewExchange.Fanout",
            routingKey: string.Empty);

            AsyncEventingBasicConsumer consumer = new AsyncEventingBasicConsumer(_connectionService.Channel);
            await _connectionService.Channel.BasicConsumeAsync(
                queue: queueName,
                autoAck: false,
                consumer: consumer
            );
            consumer.ReceivedAsync += async (model, ea) =>
            {
                var message = JsonSerializer.Serialize(ea.Body.ToArray());
                Console.WriteLine(message);
                await _connectionService.Channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
            };
        }
        // Topic Exchange 
        public async Task TopicExchangePublishAsync()
        {
            await _connectionService.Channel.ExchangeDeclareAsync(
                "RedGreenBlue",
                ExchangeType.Topic.ToString(),
                durable: true,
                autoDelete: false,
                arguments: null
            );
            var body = JsonSerializer.SerializeToUtf8Bytes(new { Topic = "Topic.Exchange" });
            await _connectionService.Channel.BasicPublishAsync("RedGreenBlue", "Red.Green.Blue", body: body);
        }
        public async Task TopicExchangeConsumeAsync()
        {
            await _connectionService.Channel.ExchangeDeclareAsync(
                "RedGreenBlue",
                ExchangeType.Topic.ToString(),
                durable: true,
                autoDelete: false,
                arguments: null);
            string queueName = (await _connectionService.Channel.QueueDeclareAsync("RedGreenBlueQueue",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null)).QueueName;
            await _connectionService.Channel.QueueBindAsync(queueName, "RedGreenBlue", "Red.Green.#");
            AsyncEventingBasicConsumer consumer = new AsyncEventingBasicConsumer(_connectionService.Channel);
            await _connectionService.Channel.BasicConsumeAsync(
                queueName,
                autoAck: true,
                consumer: consumer
            );
            consumer.ReceivedAsync += async (model, ea) =>
            {
                var message = JsonSerializer.Serialize(ea.Body.ToArray());
                Console.WriteLine(message);
            };
        }
    }
}