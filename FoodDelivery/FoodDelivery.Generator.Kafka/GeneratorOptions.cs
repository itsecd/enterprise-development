namespace FoodDelivery.Generator.Kafka;

/// <summary>
/// Параметры фоновой генерации заказов
/// </summary>
internal sealed class GeneratorOptions
{
    /// <summary>
    /// Количество заказов в партии
    /// </summary>
    public int BatchSize { get; init; }

    /// <summary>
    /// Общее количество заказов за один запуск
    /// </summary>
    public int PayloadLimit { get; init; }

    /// <summary>
    /// Пауза между партиями в секундах
    /// </summary>
    public int WaitTime { get; init; }
}
