namespace DryCleaning.Contracts.Dto;

/// <summary>Максимальная длительность обработки и клиенты с такими заказами.</summary>
public class LongestProcessingDto
{
    /// <summary>Максимальная фактическая длительность обработки в днях.</summary>
    public double DurationDays { get; set; }
    /// <summary>Клиенты с максимальной длительностью обработки заказа.</summary>
    public required IReadOnlyList<ClientDto> Clients { get; set; }
}
