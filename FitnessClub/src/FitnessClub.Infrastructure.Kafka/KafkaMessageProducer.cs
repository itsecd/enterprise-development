using Confluent.Kafka;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;

namespace FitnessClub.Infrastructure.Kafka;

public sealed class KafkaMessageProducer(
    IProducer<string, string> producer,
    IOptions<KafkaOptions> options,
    ILogger<KafkaMessageProducer> logger)
{
    private readonly ResiliencePipeline _retry = new ResiliencePipelineBuilder()
        .AddRetry(new RetryStrategyOptions
        {
            ShouldHandle = new PredicateBuilder().Handle<KafkaException>(e => KafkaErrorClassifier.IsTransient(e.Error)),
            MaxRetryAttempts = int.MaxValue,
            Delay = TimeSpan.FromSeconds(options.Value.RetryDelaySeconds),
            OnRetry = args =>
            {
                logger.LogWarning(args.Outcome.Exception, "Повтор отправки в Kafka {Attempt}", args.AttemptNumber + 1);
                return ValueTask.CompletedTask;
            }
        }).Build();

    public async Task SendAsync(string topic, Message<string, string> message, CancellationToken token)
    {
        await _retry.ExecuteAsync(async ct => await producer.ProduceAsync(topic, message, ct), token);
    }
}
