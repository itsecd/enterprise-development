using AutoServiceLab.Application.Contracts.Dtos.ServiceOrders;

namespace AutoServiceLab.Application.Contracts.Messages;

/// <summary>
/// Пакет сгенерированных заказов автосервиса
/// </summary>
public record GeneratedOrdersBatch
{
    /// <summary>
    /// Идентификатор исходного запроса
    /// </summary>
    public Guid RequestId { get; init; }

    /// <summary>
    /// Список сгенерированных заказов
    /// </summary>
    public List<ServiceOrderCreateUpdateDto> Orders { get; init; } = [];

    /// <summary>
    /// Признак последнего пакета
    /// </summary>
    public bool IsFinal { get; init; }
}

