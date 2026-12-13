namespace AutoService.Domain;

/// <summary>Число заказов клиента с повторными обращениями.</summary>
/// <param name="ClientId">Идентификатор клиента.</param>
/// <param name="FullName">Фамилия, имя и отчество.</param>
/// <param name="OrderCount">Число заказов за период.</param>
public sealed record RepeatClientCount(int ClientId, string FullName, int OrderCount);
