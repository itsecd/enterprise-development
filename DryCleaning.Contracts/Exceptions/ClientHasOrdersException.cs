namespace DryCleaning.Contracts.Exceptions;

/// <summary>Ошибка удаления клиента с заказами.</summary>
public class ClientHasOrdersException(int clientId)
    : InvalidOperationException("Нельзя удалить клиента, у которого есть заказы")
{
    /// <summary>Идентификатор клиента.</summary>
    public int ClientId { get; } = clientId;
}
