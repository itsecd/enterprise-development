using Museum.Shared;

namespace Museum.Contracts.Messages;

/// <summary>
/// Контракт билета, который генератор передаёт на сервер
/// </summary>
public sealed class TicketContract
{
    /// <summary>
    /// Идентификатор экскурсии, на которую оформляется билет
    /// </summary>
    public int TourId { get; init; }

    /// <summary>
    /// ФИО посетителя
    /// </summary>
    public required string VisitorFullName { get; init; }

    /// <summary>
    /// Номер телефона посетителя
    /// </summary>
    public required string VisitorPhone { get; init; }

    /// <summary>
    /// Дата рождения посетителя
    /// </summary>
    public DateTime VisitorBirthDate { get; init; }

    /// <summary>
    /// Тип билета
    /// </summary>
    public TicketType Type { get; init; }

    /// <summary>
    /// Стоимость билета
    /// </summary>
    public decimal Price { get; init; }
}
