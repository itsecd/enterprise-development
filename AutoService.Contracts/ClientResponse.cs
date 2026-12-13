namespace AutoService.Contracts;

/// <summary>Карточка клиента.</summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="FullName">Фамилия, имя и отчество.</param>
/// <param name="Phone">Контактный телефон, если он указан.</param>
public sealed record ClientResponse(int Id, string FullName, string? Phone);
