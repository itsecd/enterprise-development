using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Contracts.Dto;

namespace FitnessClub.Api.Messaging;

/// <summary>
/// Публикует контракты записей в Kafka-топик с подтверждением брокера
/// (<c>Acks.All</c>), идемпотентностью продюсера и экспоненциальными повторами.
/// </summary>
public sealed class KafkaBookingProducer : IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly string _topic;
    private readonly ILogger<KafkaBookingProducer> _logger;

    /// <summary>Создаёт продюсера, читая настройки Kafka из конфигурации приложения.</summary>
    public KafkaBookingProducer(IConfiguration configuration, ILogger<KafkaBookingProducer> logger)
    {
        _logger = logger;
        var bootstrap = configuration["Kafka:BootstrapServers"] ?? configuration.GetConnectionString("kafka") ?? "localhost:9092";
        _topic = configuration["Kafka:Topic"] ?? "fitnessclub-bookings";
        _producer = new ProducerBuilder<string, string>(new ProducerConfig
        {
            BootstrapServers = bootstrap,
            ClientId = "fitnessclub-api",
            MessageTimeoutMs = 10000,
            Acks = Acks.All,
            EnableIdempotence = true
        }).Build();
    }

    /// <summary>Сериализует контракт и публикует его в Kafka с повторами при сбоях.</summary>
    public async Task PublishAsync(BookingImportDto booking, CancellationToken ct)
    {
        var payload = JsonSerializer.Serialize(new BookingMessage(booking, DateTime.UtcNow));
        const int maxAttempts = 8;
        for (var attempt = 1; ; attempt++)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                await _producer.ProduceAsync(_topic,
                    new Message<string, string> { Key = booking.Id.ToString(), Value = payload }, ct);
                return;
            }
            catch (KafkaException ex) when (attempt < maxAttempts)
            {
                var delay = TimeSpan.FromSeconds(Math.Min(30, Math.Pow(2, attempt - 1)));
                _logger.LogWarning(ex, "Kafka недоступен. Повтор {Attempt}/{MaxAttempts} через {Delay} сек.", attempt, maxAttempts, delay.TotalSeconds);
                await Task.Delay(delay, ct);
            }
        }
    }

    /// <inheritdoc/>
    public void Dispose() => _producer.Dispose();
}
