namespace DryCleaning.Contracts.Dtos;

/// <summary>
/// DTO для регистрации нового клиента
/// </summary>
/// <param name="FullName">ФИО клиента</param>
/// <param name="PhoneNumber">Номер телефона клиента</param>
public record CreateClientDto(string FullName, string PhoneNumber);
