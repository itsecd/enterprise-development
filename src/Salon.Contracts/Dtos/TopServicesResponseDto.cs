namespace Salon.Contracts.Dtos;

/// <summary>
/// Ответ API с топом популярных услуг.
/// </summary>
public class TopServicesResponseDto
{
    /// <summary>Общее количество услуг, попавших в топ.</summary>
    public int Total { get; set; }

    /// <summary>Список популярных услуг.</summary>
    public List<TopServiceDto> Top { get; set; } = [];
}