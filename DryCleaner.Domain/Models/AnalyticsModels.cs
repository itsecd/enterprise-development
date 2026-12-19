namespace DryCleaner.Domain.Models;

/// <summary>
/// Результат аналитики по клиентам
/// </summary>
public record CustomerOrderCountResult(int CustomerId, string CustomerName, int OrderCount);

/// <summary>
/// Результат аналитики по категориям
/// </summary>
public record CategoryOrderCountResult(int CategoryId, string CategoryName, int OrderCount);

/// <summary>
/// Результат аналитики по тратам клиента
/// </summary>
public record CustomerTotalSpentResult(int CustomerId, string CustomerName, string? Patronymic, decimal TotalSpentAmount);

/// <summary>
/// Результат аналитики по времени обработки
/// </summary>
public record CustomerProcessingTimeResult(int CustomerId, string CustomerName, int CompletionDays);