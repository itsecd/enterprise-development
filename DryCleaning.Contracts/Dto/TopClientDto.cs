namespace DryCleaning.Contracts.Dto;

/// <summary>Клиент и количество сданных им изделий за период.</summary>
public class TopClientDto
{
    /// <summary>Идентификатор клиента.</summary>
    public int ClientId { get; set; }
    /// <summary>ФИО клиента.</summary>
    public required string FullName { get; set; }
    /// <summary>Контактный телефон клиента.</summary>
    public required string PhoneNumber { get; set; }
    /// <summary>Количество сданных изделий за период.</summary>
    public int ItemCount { get; set; }
}
