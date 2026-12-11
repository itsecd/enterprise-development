namespace CarWash.Domain;

/// <summary>
/// Количество посещений клиента, рассчитанное по числу его заказов
/// </summary>
public sealed record CustomerVisitCount(int CustomerId, int VisitCount);