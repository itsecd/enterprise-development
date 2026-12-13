namespace AutoService.Contracts;

/// <summary>Карточка автомобиля и идентификатор владельца.</summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="ClientId">Идентификатор клиента.</param>
/// <param name="GovNumber">Государственный регистрационный номер.</param>
/// <param name="Brand">Марка автомобиля.</param>
/// <param name="Model">Модель автомобиля.</param>
/// <param name="Year">Год выпуска.</param>
public sealed record CarResponse(int Id, int ClientId, string GovNumber, string Brand, string Model, int Year);
