using Confluent.Kafka;
using Microsoft.Extensions.Configuration;

namespace OutboxPatternMaster.Infrastructure.Kafka;

public class KafkaProducer : IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly string _topic;

    public KafkaProducer(IConfiguration configuration)
    {
        var config = new ProducerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"] ?? "localhost:9092"
        };
        _producer = new ProducerBuilder<string, string>(config).Build();
        _topic = configuration["Kafka:Topic"] ?? "outbox-events";
    }

    public async Task PublishAsync(string key, string message)
    {
        await _producer.ProduceAsync(_topic, new Message<string, string>
        {
            Key = key,
            Value = message
        });
    }

    public void Dispose()
    {
        _producer?.Flush(TimeSpan.FromSeconds(10));
        _producer?.Dispose();
    }
}
