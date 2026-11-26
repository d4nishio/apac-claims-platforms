namespace ClaimsPlatform.Api.Messaging;

/// <summary>Common Kafka envelope for claim domain events.</summary>
public sealed record ClaimEventMessage(
    string EventType,
    Guid ClaimId,
    string Summary,
    DateTimeOffset OccurredAt);
