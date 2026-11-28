using TransportCompany.Application.Contracts.Clients;

namespace TransportCompany.Application.Contracts.Analytics;

/// <summary>
/// Результат аналитики: клиент и общая сумма его затрат на перевозки
/// </summary>
public record ClientTotalCostResponse
{
    /// <summary>
    /// Данные клиента
    /// </summary>
    public required ClientResponse Client { get; init; }

    /// <summary>
    /// Общая сумма затрат на перевозки
    /// </summary>
    public decimal TotalCost { get; init; }
}