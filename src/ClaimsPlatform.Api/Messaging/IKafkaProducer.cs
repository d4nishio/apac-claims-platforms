namespace ClaimsPlatform.Api.Messaging;

public interface IKafkaProducer
{
    Task PublishAsync(ClaimEventMessage eventMessage, CancellationToken cancellationToken = default);
}
