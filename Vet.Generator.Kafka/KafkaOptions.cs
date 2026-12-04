namespace Vet.Generator.Kafka;

/// <summary>
/// Настройки подключения к Kafka
/// </summary>
public sealed class KafkaOptions
{
    /// <summary>
    /// Адреса брокеров Kafka
    /// </summary>
    public string BootstrapServers { get; set; } = "localhost:9092";

    /// <summary>
    /// Основной топик сообщений
    /// </summary>
    public string Topic { get; set; } = "vet.appointments";

    /// <summary>
    /// Топик недоставленных сообщений
    /// </summary>
    public string DltTopic { get; set; } = "vet.appointments-dlt";
}
