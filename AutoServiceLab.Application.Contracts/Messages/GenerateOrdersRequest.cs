namespace AutoServiceLab.Application.Contracts.Messages;

/// <summary>
/// Запрос на генерацию заказов автосервиса
/// </summary>
public record GenerateOrdersRequest
{
    /// <summary>
    /// Идентификатор запроса
    /// </summary>
    public Guid RequestId { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Идентификаторы клиентов
    /// </summary>
    public List<int> ClientIds { get; init; } = [];

    /// <summary>
    /// Идентификаторы автомобилей
    /// </summary>
    public List<int> CarIds { get; init; } = [];

    /// <summary>
    /// Общее количество заказов для генерации
    /// </summary>
    public int Count { get; init; }
}

