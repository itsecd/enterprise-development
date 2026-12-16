namespace FoodDelivery.Generator.Options;

/// <summary>
/// Настройки генерации и потоковой отправки заказов
/// </summary>
public class GeneratorOptions
{
    /// <summary>
    /// Количество заказов в одной пачке потока
    /// </summary>
    public int BatchSize { get; set; } = 5;

    /// <summary>
    /// Общее количество генерируемых заказов за один поток
    /// </summary>
    public int PayloadLimit { get; set; } = 20;

    /// <summary>
    /// Интервал ожидания между отправкой пачек в секундах
    /// </summary>
    public int WaitTime { get; set; } = 1;
}
