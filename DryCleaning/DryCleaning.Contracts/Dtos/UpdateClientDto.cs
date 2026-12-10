namespace DryCleaning.Contracts.Dtos;

/// <summary>
/// DTO для обновления данных клиента
/// </summary>
/// <param name="FullName">ФИО клиента</param>
/// <param name="PhoneNumber">Номер телефона клиента</param>
public record UpdateClientDto(string FullName, string PhoneNumber);
