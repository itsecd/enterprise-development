namespace FitnessClub.Infrastructure.Kafka.Configuration;

public sealed class KafkaTopicCatalog(
    IReadOnlyDictionary<string, KafkaStreamOptions> streams)
{
    public KafkaStreamOptions GetStream(string name)
    {
        if (!streams.TryGetValue(name, out var stream))
        {
            throw new InvalidOperationException(
                $"Поток Kafka '{name}' не зарегистрирован.");
        }

        return stream;
    }

    public IEnumerable<KafkaStreamOptions> GetAllStreams()
    {
        return streams.Values;
    }

    public IEnumerable<KafkaTopicOptions> GetAllTopics()
    {
        return streams.Values.SelectMany(stream =>
            new[]
            {
                stream.Main,
                stream.Retry,
                stream.DeadLetter
            });
    }
}