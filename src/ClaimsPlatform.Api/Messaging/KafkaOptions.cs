namespace ClaimsPlatform.Api.Messaging;

public sealed class KafkaOptions
{
    public const string SectionName = "Kafka";

    public string BootstrapServers { get; init; } = "localhost:9092";
    public string Topic { get; init; } = "claims.events";
    public string ConsumerGroupId { get; init; } = "claims-platform-audit";
}
