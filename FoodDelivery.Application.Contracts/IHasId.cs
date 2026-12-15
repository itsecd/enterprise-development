namespace FoodDelivery.Application.Contracts;

/// <summary>
/// Базовый контракт для объектов передачи данных, имеющих идентификатор.
/// </summary>
/// <typeparam name="TKey">Тип идентификатора.</typeparam>
public interface IHasId<out TKey>
    where TKey : struct
{
    /// <summary>
    /// Уникальный идентификатор сущности.
    /// </summary>
    public TKey Id { get; }
}
