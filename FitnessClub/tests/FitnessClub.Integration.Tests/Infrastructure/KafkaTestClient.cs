using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Infrastructure.Kafka;

namespace FitnessClub.Integration.Tests.Infrastructure;

internal sealed class KafkaTestClient : IDisposable
{
    private const string BookingTopic = "fitnessclub.bookings.v1";
    private readonly IProducer<string, string> _producer;
    private readonly IConsumer<string, string> _errors;

    public KafkaTestClient(string broker)
    {
        _producer = new ProducerBuilder<string, string>(new ProducerConfig
        {
            BootstrapServers = broker,
            AllowAutoCreateTopics = false
        }).Build();
        _errors = new ConsumerBuilder<string, string>(new ConsumerConfig
        {
            BootstrapServers = broker,
            GroupId = Guid.NewGuid().ToString("N"),
            EnableAutoCommit = false,
            AllowAutoCreateTopics = false
        }).Build();

        _errors.Assign(new TopicPartitionOffset("fitnessclub.bookings.dlt.v1", 0, Offset.Beginning));
    }

    public Task<DeliveryResult<string, string>> SendAsync(string body, CancellationToken token) =>
        _producer.ProduceAsync(BookingTopic, new Message<string, string>
        {
            Key = Guid.NewGuid().ToString("N"),
            Value = body
        }, token);

    public DeadLetterMessage ReadFailure(Offset firstOffset, CancellationToken token)
    {
        while (true)
        {
            var record = _errors.Consume(token);
            var failure = JsonSerializer.Deserialize<DeadLetterMessage>(record.Message.Value)
                ?? throw new InvalidDataException("Пустая запись в DLT.");
            if (failure.Offset >= firstOffset.Value)
                return failure;
        }
    }

    public void Dispose()
    {
        _errors.Close();
        _errors.Dispose();
        _producer.Dispose();
    }
}
