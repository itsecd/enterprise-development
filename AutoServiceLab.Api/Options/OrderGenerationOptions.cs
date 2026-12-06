namespace AutoServiceLab.Api.Options;

/// <summary>
/// Настройки генерации заказов
/// </summary>
public class OrderGenerationOptions
{
    /// <summary>
    /// Название секции конфигурации
    /// </summary>
    public const string SectionName = "OrderGeneration";

    /// <summary>
    /// Количество заказов для генерации
    /// </summary>
    public int Count { get; set; } = 50;

    /// <summary>
    /// Интервал ожидания между пакетами в секундах
    /// </summary>
    public int WaitTime { get; set; } = 10;

    /// <summary>
    /// Тема NATS для отправки запроса на генерацию
    /// </summary>
    public string RequestSubject { get; set; } =
        "autoservice.orders.generate";
}