using Confluent.Kafka;

namespace FitnessClub.Infrastructure.Kafka.Configuration;

internal static class KafkaClientConfigFactory
{
    public static ProducerConfig CreateProducer(
        KafkaConnectionOptions connection,
        KafkaProducerOptions options)
    {
        return new ProducerConfig
        {
            BootstrapServers = connection.BootstrapServers,
            Acks = Acks.All,
            EnableIdempotence = true,
            MessageTimeoutMs = options.MessageTimeoutMs,
            AllowAutoCreateTopics = false
        };
    }

    public static ConsumerConfig CreateConsumer(
        KafkaConnectionOptions connection,
        KafkaConsumerOptions options)
    {
        return new ConsumerConfig
        {
            BootstrapServers = connection.BootstrapServers,
            GroupId = options.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            EnableAutoOffsetStore = false,
            AllowAutoCreateTopics = false
        };
    }

    public static AdminClientConfig CreateAdmin(
        KafkaConnectionOptions connection)
    {
        return new AdminClientConfig
        {
            BootstrapServers = connection.BootstrapServers
        };
    }
}