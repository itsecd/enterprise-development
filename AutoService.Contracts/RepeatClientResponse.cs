namespace AutoService.Contracts;

/// <summary>Клиент с повторными обращениями за выбранный период.</summary>
/// <param name="ClientId">Идентификатор клиента.</param>
/// <param name="FullName">Фамилия, имя и отчество.</param>
/// <param name="OrderCount">Количество заказов.</param>
public sealed record RepeatClientResponse(int ClientId, string FullName, int OrderCount);
