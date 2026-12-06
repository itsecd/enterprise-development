namespace AutoServiceLab.Generator.Nats.Host.Options;

/// <summary>
/// Настройки генератора заказов через NATS
/// </summary>
public class NatsGeneratorOptions
{
    /// <summary>
    /// Название секции конфигурации
    /// </summary>
    public const string SectionName = "Generator";

    /// <summary>
    /// Количество заказов в одном пакете
    /// </summary>
    public int BatchSize { get; set; } = 10;

    /// <summary>
    /// Максимальное количество заказов для одной генерации
    /// </summary>
    public int PayloadLimit { get; set; } = 50;

    /// <summary>
    /// Интервал ожидания между пакетами в секундах
    /// </summary>
    public int WaitTime { get; set; } = 2;

    /// <summary>
    /// Тема NATS для получения запросов на генерацию
    /// </summary>
    public string RequestSubject { get; set; } =
        "autoservice.orders.generate";

    /// <summary>
    /// Тема NATS для отправки сгенерированных заказов
    /// </summary>
    public string ResponseSubject { get; set; } =
        "autoservice.orders.generated";

    /// <summary>
    /// Тема NATS для отправки сигнала готовности генератора
    /// </summary>
    public string ReadySubject { get; set; } =
        "autoservice.generator.ready";
}
