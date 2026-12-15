namespace AutoService.Domain;

/// <summary>Учитывает успешно обработанные сообщения о заказах.</summary>
public interface IOrderImportReceiptRepository
{
    /// <summary>Проверяет наличие отметки о сохранении заказа.</summary>
    public Task<bool> ContainsAsync(Guid messageId, CancellationToken cancellationToken);

    /// <summary>Регистрирует отметку в текущей единице работы.</summary>
    public void Add(Guid messageId);
}
