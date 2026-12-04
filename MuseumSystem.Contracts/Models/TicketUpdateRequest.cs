using System.ComponentModel.DataAnnotations;
using MuseumSystem.Shared.Enums;

namespace MuseumSystem.Contracts.Models;

/// <summary>
/// Данные для обновления билета
/// </summary>
public class TicketUpdateRequest
{
    /// <summary>
    /// Идентификатор экскурсии
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Идентификатор экскурсии должен быть больше нуля")]
    public int ExcursionId { get; set; }

    /// <summary>
    /// Идентификатор посетителя
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Идентификатор посетителя должен быть больше нуля")]
    public int VisitorId { get; set; }

    /// <summary>
    /// Тип билета (взрослый/льготный)
    /// </summary>
    [Required]
    public TicketType Type { get; set; }

    /// <summary>
    /// Цена билета
    /// </summary>
    [Range(0, 1000000)]
    public decimal Price { get; set; }
}
