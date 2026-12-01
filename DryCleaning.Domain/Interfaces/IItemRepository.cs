namespace DryCleaning.Domain.Interfaces;

/// <summary>Хранилище изделий.</summary>
public interface IItemRepository
{
    /// <summary>Возвращает список изделий.</summary>
    public Task<IReadOnlyList<Item>> GetAllAsync();

    /// <summary>Возвращает изделия указанной категории.</summary>
    /// <param name="categoryId">Идентификатор категории.</param>
    public Task<IReadOnlyList<Item>> GetByCategoryIdAsync(int categoryId);

    /// <summary>Возвращает изделие по идентификатору.</summary>
    /// <param name="id">Идентификатор изделия.</param>
    /// <returns>Результат запроса или null, если соответствующие данные отсутствуют.</returns>
    public Task<Item?> GetByIdAsync(int id);

    /// <summary>Добавляет изделие.</summary>
    /// <param name="item">Данные изделия.</param>
    public Task<Item> AddAsync(Item item);

    /// <summary>Обновляет данные изделия.</summary>
    /// <param name="item">Данные изделия.</param>
    /// <returns>true, если запись найдена и операция выполнена.</returns>
    public Task<bool> UpdateAsync(Item item);

    /// <summary>Удаляет изделие.</summary>
    /// <param name="id">Идентификатор изделия.</param>
    /// <returns>true, если запись найдена и операция выполнена.</returns>
    public Task<bool> DeleteAsync(int id);

    /// <summary>Проверяет, есть ли изделия указанной категории.</summary>
    /// <param name="categoryId">Идентификатор категории.</param>
    public Task<bool> HasItemsForCategoryAsync(int categoryId);
}
