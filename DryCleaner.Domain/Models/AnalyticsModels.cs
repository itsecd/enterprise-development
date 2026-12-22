namespace DryCleaner.Domain.Models;

/// <summary>
/// Результат аналитики по клиентам
/// </summary>
public record CustomerOrderCountResult(
    int CustomerId,
    string LastName,
    string FirstName,
    int OrderCount);

/// <summary>
/// Результат аналитики по категориям
/// </summary>
public record CategoryOrderCountResult(int CategoryId, string CategoryName, int OrderCount);

/// <summary>
/// Результат аналитики по тратам клиента
/// </summary>
public record CustomerTotalSpentResult(
    int CustomerId,
    string LastName,
    string FirstName,
    string? Patronymic,
    decimal TotalSpentAmount);

/// <summary>
/// Результат аналитики по времени обработки
/// </summary>
public record CustomerProcessingTimeResult(
    int CustomerId,
    string LastName,
    string FirstName,
    int CompletionDays);