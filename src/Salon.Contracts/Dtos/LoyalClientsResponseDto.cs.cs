namespace Salon.Contracts.Dtos;

/// <summary>
/// Ответ API со списком лояльных клиентов.
/// </summary>
public class LoyalClientsResponseDto
{
    /// <summary>Количество найденных клиентов.</summary>
    public int Count { get; set; }

    /// <summary>Список клиентов.</summary>
    public List<LoyalClientDto> Clients { get; set; } = [];
}