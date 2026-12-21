using DryCleaning.Domain.Entities;

namespace DryCleaning.Domain.Interfaces;

/// <summary>Репозиторий пакетного сохранения импортированных сущностей химчистки</summary>
public interface IIngestionRepository
{
    /// <summary>Сохраняет пакет категорий, клиентов, изделий и заказов одной транзакцией</summary>
    /// <param name="categories">Коллекция категорий</param>
    /// <param name="customers">Коллекция клиентов</param>
    /// <param name="items">Коллекция изделий</param>
    /// <param name="orders">Коллекция заказов</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task SaveBatchAsync(
    IReadOnlyCollection<ItemCategory> categories,
    IReadOnlyCollection<Customer> customers,
    IReadOnlyCollection<Item> items,
    IReadOnlyCollection<Order> orders,
    CancellationToken cancellationToken = default);
}