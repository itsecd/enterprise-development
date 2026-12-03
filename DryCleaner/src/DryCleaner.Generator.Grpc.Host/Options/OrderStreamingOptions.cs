namespace DryCleaner.Generator.Grpc.Host.Options;

/// <summary>
/// Настройки потоковой генерации заказов
/// </summary>
public class OrderStreamingOptions
{
    /// <summary>
    /// Количество пакетов заказов
    /// </summary>
    public int BatchCount { get; set; }

    /// <summary>
    /// Количество заказов в одном пакете
    /// </summary>
    public int BatchSize { get; set; }

    /// <summary>
    /// Задержка между отправками пакетов в миллисекундах
    /// </summary>
    public int DelayMilliseconds { get; set; }
}
