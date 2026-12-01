namespace MuseumSystem.Contracts.Models;

/// <summary>
/// Результат приема пакета контрактов из шины сообщений
/// </summary>
/// <param name="Saved">Количество успешно сохраненных билетов</param>
/// <param name="Rejected">Список отсеянных контрактов с причинами</param>
public record BatchReceiveResult(int Saved, IList<RejectedTicket> Rejected);

/// <summary>
/// Информация об отсеянном контракте
/// </summary>
/// <param name="Ticket">Контракт билета, который не удалось сохранить</param>
/// <param name="Reason">Причина отсева</param>
public record RejectedTicket(TicketCreateRequest Ticket, string Reason);
