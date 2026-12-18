namespace HotelSystem.Domain.Repositories;

/// <summary>
/// Результат подсчёта суммарной стоимости проживания клиента
/// </summary>
public record TopClientByCostResult(
    string LastName,
    string FirstName,
    string? Patronymic,
    decimal TotalCost);