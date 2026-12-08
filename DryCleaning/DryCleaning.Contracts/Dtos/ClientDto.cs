namespace DryCleaning.Contracts.Dtos;

/// <summary>
/// DTO для отображения данных о клиенте
/// </summary>
/// <param name="Id">Уникальный идентификатор клиента</param>
/// <param name="FullName">ФИО клиента</param>
/// <param name="PhoneNumber">Номер телефона клиента</param>
public record ClientDto(int Id, string FullName, string PhoneNumber);
