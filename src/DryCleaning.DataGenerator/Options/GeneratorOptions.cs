namespace DryCleaning.DataGenerator.Options;

/// <summary>Настройки генерации тестовых данных химчистки</summary>
public sealed class GeneratorOptions
{
    /// <summary>Название секции конфигурации</summary>
    public const string SectionName = "Generator";

    /// <summary>Количество генерируемых категорий</summary>
    public int CategoriesCount { get; init; } = 8;

    /// <summary>Количество генерируемых клиентов</summary>
    public int CustomersCount { get; init; } = 15;

    /// <summary>Количество генерируемых изделий</summary>
    public int ItemsCount { get; init; } = 25;

    /// <summary>Количество генерируемых заказов</summary>
    public int OrdersCount { get; init; } = 35;

    /// <summary>Максимальное число повторных попыток подключения к gRPC-серверу</summary>
    public int MaxRetryAttempts { get; init; } = 10;

    /// <summary>Пауза в секундах между повторными попытками подключения</summary>
    public int RetryDelaySeconds { get; init; } = 5;
}