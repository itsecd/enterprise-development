namespace FitnessClub.Infrastructure.Kafka.Configuration;

public sealed record KafkaStreamOptions(
    KafkaTopicOptions Main,
    KafkaTopicOptions Retry,
    KafkaTopicOptions DeadLetter,
    KafkaConsumerOptions Consumer);