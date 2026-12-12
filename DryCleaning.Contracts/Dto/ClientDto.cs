namespace DryCleaning.Contracts.Dto;

/// <summary>Карточка клиента.</summary>
public class ClientDto
{
    /// <summary>Идентификатор клиента.</summary>
    public int ClientId { get; set; }
    /// <summary>ФИО клиента.</summary>
    public required string FullName { get; set; }
    /// <summary>Контактный телефон клиента.</summary>
    public required string PhoneNumber { get; set; }
}
