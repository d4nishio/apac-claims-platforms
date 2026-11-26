using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Options;

namespace ClaimsPlatform.Api.Messaging;

public sealed class KafkaProducer : IKafkaProducer, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly KafkaOptions _options;

    public KafkaProducer(IOptions<KafkaOptions> options)
    {
        _options = options.Value;

        var config = new ProducerConfig
        {
            BootstrapServers = _options.BootstrapServers,
            Acks = Acks.All,
            EnableIdempotence = true
        };

        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task PublishAsync(ClaimEventMessage eventMessage, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(eventMessage);
        var message = new Message<string, string>
        {
            Key = eventMessage.ClaimId.ToString(),
            Value = json
        };

        await _producer.ProduceAsync(_options.Topic, message, cancellationToken);
    }

    public void Dispose()
    {
        _producer.Flush(TimeSpan.FromSeconds(5));
        _producer.Dispose();
    }
}
