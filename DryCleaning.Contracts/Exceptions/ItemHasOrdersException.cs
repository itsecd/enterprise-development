namespace DryCleaning.Contracts.Exceptions;

/// <summary>Ошибка удаления изделия, указанного в заказе.</summary>
public class ItemHasOrdersException(int itemId)
    : InvalidOperationException("Нельзя удалить изделие, с которым связаны заказы")
{
    /// <summary>Идентификатор изделия.</summary>
    public int ItemId { get; } = itemId;
}
