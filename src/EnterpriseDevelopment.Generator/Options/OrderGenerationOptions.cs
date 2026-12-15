namespace EnterpriseDevelopment.Generator.Options;

/// <summary>
/// Настройки генерации заказов
/// </summary>
public class OrderGenerationOptions
{
    /// <summary>
    /// Имя секции конфигурации
    /// </summary>
    public const string SectionName = "OrderGeneration";

    /// <summary>
    /// Количество пакетов заказов
    /// </summary>
    public int BatchCount { get; set; }

    /// <summary>
    /// Количество заказов в пакете
    /// </summary>
    public int BatchSize { get; set; }

    /// <summary>
    /// Задержка между пакетами в миллисекундах
    /// </summary>
    public int DelayMilliseconds { get; set; }

    /// <summary>
    /// Максимальное количество уникальных блюд в одном заказе
    /// </summary>
    public int MaxDishesPerOrder { get; set; }

    /// <summary>
    /// Минимальная длительность доставки в минутах
    /// </summary>
    public int MinDeliveryMinutes { get; set; }

    /// <summary>
    /// Максимальная длительность доставки в минутах
    /// </summary>
    public int MaxDeliveryMinutes { get; set; }
}
