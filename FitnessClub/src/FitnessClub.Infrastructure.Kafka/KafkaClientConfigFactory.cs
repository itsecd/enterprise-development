using Confluent.Kafka;

namespace FitnessClub.Infrastructure.Kafka;

internal static class KafkaClientConfigFactory
{
public static ProducerConfig CreateProducer(
    KafkaOptions options)
{
    return new ProducerConfig
    {
        BootstrapServers = options.BootstrapServers,
        Acks = Acks.All,
        EnableIdempotence = true,
        MessageTimeoutMs = 30_000,
        AllowAutoCreateTopics = false
    };
}

    public static ConsumerConfig CreateConsumer(
        KafkaOptions options)
    {
        return new ConsumerConfig
        {
            BootstrapServers = options.BootstrapServers,
            GroupId = options.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        };
    }

    public static AdminClientConfig CreateAdmin(
        KafkaOptions options)
    {
        return new AdminClientConfig
        {
            BootstrapServers = options.BootstrapServers
        };
    }
}