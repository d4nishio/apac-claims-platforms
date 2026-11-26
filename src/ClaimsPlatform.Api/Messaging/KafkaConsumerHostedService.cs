using System.Text.Json;
using ClaimsPlatform.Api.Audit;
using ClaimsPlatform.Api.Data;
using Confluent.Kafka;
using Microsoft.Extensions.Options;

namespace ClaimsPlatform.Api.Messaging;

public sealed class KafkaConsumerHostedService : BackgroundService
{
    private readonly KafkaOptions _options;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<KafkaConsumerHostedService> _logger;

    public KafkaConsumerHostedService(
        IOptions<KafkaOptions> options,
        IServiceScopeFactory scopeFactory,
        ILogger<KafkaConsumerHostedService> logger)
    {
        _options = options.Value;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = _options.BootstrapServers,
            GroupId = _options.ConsumerGroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        };

        using var consumer = new ConsumerBuilder<string, string>(config).Build();

        try
        {
            consumer.Subscribe(_options.Topic);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = consumer.Consume(stoppingToken);
                    if (result?.Message is null)
                    {
                        continue;
                    }

                    var eventMessage = JsonSerializer.Deserialize<ClaimEventMessage>(result.Message.Value);
                    if (eventMessage is null)
                    {
                        _logger.LogWarning("Ignored Kafka message with an empty claim event payload.");
                        consumer.Commit(result);
                        continue;
                    }

                    await using var scope = _scopeFactory.CreateAsyncScope();
                    var db = scope.ServiceProvider.GetRequiredService<ClaimsDbContext>();

                    db.ClaimEventLogs.Add(new ClaimEventLog
                    {
                        ClaimId = eventMessage.ClaimId,
                        EventType = eventMessage.EventType,
                        Summary = eventMessage.Summary,
                        OccurredAt = eventMessage.OccurredAt
                    });

                    await db.SaveChangesAsync(stoppingToken);
                    consumer.Commit(result);
                }
                catch (ConsumeException ex)
                {
                    _logger.LogWarning(ex, "Kafka consume error. The consumer will retry.");
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (JsonException ex)
                {
                    _logger.LogWarning(ex, "Ignored a Kafka message with invalid claim event JSON.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Could not record a claim event into the audit log. The message will be retried.");
                    await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Normal application shutdown.
        }
        finally
        {
            consumer.Close();
        }
    }
}
