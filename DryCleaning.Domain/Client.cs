namespace DryCleaning.Domain;

/// <summary>
/// Клиент химчистки
/// </summary>
public class Client
{
    /// <summary>Идентификатор клиента.</summary>
    public int ClientId { get; set; }
    /// <summary>ФИО клиента.</summary>
    public required string FullName { get; set; }
    /// <summary>Контактный телефон клиента.</summary>
    public required string PhoneNumber { get; set; }
}
