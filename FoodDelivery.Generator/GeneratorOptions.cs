namespace FoodDelivery.Generator;

/// <summary>
/// Параметры генерации и потоковой отправки контрактов.
/// </summary>
public sealed class GeneratorOptions
{
    public const string SectionName = "GeneratorOptions";

    /// <summary>
    /// Количество контрактов, отправляемых в рамках одного gRPC-потока.
    /// </summary>
    public int BatchSize { get; set; } = 10;

    /// <summary>
    /// Пауза между отправкой отдельных сообщений внутри потока (в миллисекундах).
    /// </summary>
    public int SendIntervalMilliseconds { get; set; } = 500;

    /// <summary>
    /// Пауза между сеансами потоковой отправки (в секундах).
    /// </summary>
    public int BatchPauseSeconds { get; set; } = 15;
}