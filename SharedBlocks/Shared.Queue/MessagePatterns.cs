using RabbitMQ.Client;

namespace SharedBlocks.Shared.Queue
{
    public class MessagePatterns
    {
        // Doğrudan mesaj gönderip bu mesajın tüketilme stratejisinde kullanılan yaygın pattern'dır.
        public void P2PMessagePattern()
        {
            // Direct Exchange'in en basit haliyle kullanımı denilebilir.
        }
        // Bir mesajın birden fazla consumer'ın tüketilmesi için ideal yaklaşımdır.
        // Genellikle Fanout kullanılmaktadır.
        public void PublishSubscribePattern()
        {
        }
        // Work Queue Birden fazla consumer arasından sadece bir consumer'ın tüketmesi isteniyorsa tercih edilir.
        // Mesajlar kalıcı olur (BasicProperties.Persistent = true), (AutoAck = true) olarak kullanılır. 
        public void WorkQueuePattern()
        { }
        // Request / Response bir publish işleminden sonra consumer'dan işleme dair mesaj almak isteniyorsa tercih edilir.
        // Publish ederken BasicProperties ile CorrelationId ve ReplyTo belirtilmelidir.
        // ReplyTo Publisher'ın Consumer olarak dinleyeceği kuyruk adıdır.
        // Consumer kendisine gelen kuyruğu inceler işini tamamlar ve Publisher'dan gelen BasicProperties'da ki ReplyTo'ya Publish eder.
        // Publisher kendisindeki CorrelationId'yi check eder aynı Id'ye sahip ReplyTo Queue'ne gelen mesajı dinler.
        // Böylelikle Publisher ve Consumer arasında 1-1 iliski olur.
        // Burada hem Publish hem de Consumer pub/sub yapmak durumundadır. 
        public void RequestResponsePattern()
        {
            BasicProperties basicProperties = new BasicProperties();
            basicProperties.CorrelationId = Guid.NewGuid().ToString();
            basicProperties.ReplyTo = "ConsumerBuQueue'ya Message atar, Publisher kendi verdiği" +
            "CorrelationId'yi (sender,ea)'dan ea.Properties.CorrelationId'ye bakarak check eder." +
            "Aynı Id'ye sahip ReplyTo Queue'ne gelen mesajı dinler.";
        }
    }
}