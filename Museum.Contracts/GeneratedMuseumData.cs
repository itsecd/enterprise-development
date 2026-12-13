using Museum.Shared.Enums;

namespace Museum.Contracts;

/// <summary>
/// Связанный набор данных музея, передаваемый генератором серверу.
/// </summary>
/// <param name="Exhibition">Данные новой выставки.</param>
/// <param name="Tour">Данные новой экскурсии по выставке.</param>
/// <param name="Visitor">Данные нового посетителя.</param>
/// <param name="TicketType">Тип билета на экскурсию.</param>
/// <param name="TicketPrice">Стоимость билета.</param>
public record GeneratedMuseumData(
    ExhibitionRequest Exhibition,
    TourRequest Tour,
    VisitorRequest Visitor,
    TicketType TicketType,
    decimal TicketPrice);
