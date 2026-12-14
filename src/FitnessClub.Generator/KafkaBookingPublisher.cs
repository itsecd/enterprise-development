using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Contracts.Dto;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Generator;

/// <summary>
/// Публикует контракты записей в Kafka-топик напрямую (вариант 35:
/// генератор сам является продюсером Kafka). Использует подтверждение
/// брокера (<c>Acks.All</c>), идемпотентность продюсера и экспоненциальные
/// повторы при сбоях публикации.
/// </summary>
public sealed class KafkaBookingPublisher : IDisposable
{
    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IProducer<string, string> _producer;
    private readonly string _topic;
    private readonly ILogger<KafkaBookingPublisher> _logger;

    /// <summary>Создаёт продюсера для указанного bootstrap-сервера и топика.</summary>
    public KafkaBookingPublisher(string bootstrapServers, string topic, ILogger<KafkaBookingPublisher> logger)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bootstrapServers);
        ArgumentException.ThrowIfNullOrWhiteSpace(topic);
        _topic = topic;
        _logger = logger;
        _producer = new ProducerBuilder<string, string>(new ProducerConfig
        {
            BootstrapServers = bootstrapServers,
            ClientId = "fitnessclub-generator",
            MessageTimeoutMs = 10000,
            Acks = Acks.All,
            EnableIdempotence = true,
            AllowAutoCreateTopics = true
        }).Build();
    }

    /// <summary>Публикует пакет контрактов в Kafka с повторами при сбоях.</summary>
    /// <returns>Количество успешно опубликованных контрактов.</returns>
    public async Task<int> PublishAsync(IReadOnlyList<BookingImportDto> batch, CancellationToken cancellationToken)
    {
        var published = 0;
        const int maxAttempts = 8;
        foreach (var booking in batch)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var payload = JsonSerializer.Serialize(booking, _jsonOptions);
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    await _producer.ProduceAsync(_topic,
                        new Message<string, string> { Key = booking.Id.ToString(), Value = payload },
                        cancellationToken);
                    published++;
                    break;
                }
                catch (KafkaException ex) when (attempt < maxAttempts && !cancellationToken.IsCancellationRequested)
                {
                    var delay = TimeSpan.FromSeconds(Math.Min(30, Math.Pow(2, attempt - 1)));
                    _logger.LogWarning(ex,
                        "Kafka недоступен. Повтор {Attempt}/{Max} для записи {BookingId} через {Delay} с.",
                        attempt, maxAttempts, booking.Id, delay.TotalSeconds);
                    await Task.Delay(delay, cancellationToken);
                }
            }
        }

        _logger.LogInformation("Опубликовано контрактов в топик {Topic}: {Count}.", _topic, published);
        return published;
    }

    /// <inheritdoc/>
    public void Dispose() => _producer.Dispose();
}
