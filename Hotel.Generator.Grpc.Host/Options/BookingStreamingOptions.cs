namespace Hotel.Generator.Grpc.Host.Options;

/// <summary>
/// Настройки потоковой генерации бронирований
/// </summary>
public class BookingStreamingOptions
{
    /// <summary>
    /// Количество броней для отправки
    /// </summary>
    public int BookingCount { get; set; } = 10;

    /// <summary>
    /// Задержка между отправками одной броней
    /// </summary>
    public int DelayMilliseconds { get; set; } = 100;

    /// <summary>
    /// Задержка между циклом отправки
    /// </summary>
    public int DelaySeconds { get; set; } = 15;
}