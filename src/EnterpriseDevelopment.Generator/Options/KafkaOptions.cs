namespace EnterpriseDevelopment.Generator.Options;

/// <summary>
/// Настройки публикации сгенерированных заказов в Kafka
/// </summary>
public class KafkaOptions
{
    /// <summary>
    /// Имя секции конфигурации
    /// </summary>
    public const string SectionName = "Kafka";

    /// <summary>
    /// Название топика для сгенерированных заказов
    /// </summary>
    public string Topic { get; set; } = string.Empty;
}
