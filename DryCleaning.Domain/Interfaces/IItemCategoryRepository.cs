namespace DryCleaning.Domain.Interfaces;

/// <summary>Хранилище категорий изделий.</summary>
public interface IItemCategoryRepository
{
    /// <summary>Возвращает список категорий изделий.</summary>
    public Task<IReadOnlyList<ItemCategory>> GetAllAsync();

    /// <summary>Возвращает категорию по идентификатору.</summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <returns>Результат запроса или null, если соответствующие данные отсутствуют.</returns>
    public Task<ItemCategory?> GetByIdAsync(int id);

    /// <summary>Добавляет категорию.</summary>
    /// <param name="category">Данные категории.</param>
    public Task<ItemCategory> AddAsync(ItemCategory category);

    /// <summary>Обновляет данные категории.</summary>
    /// <param name="category">Данные категории.</param>
    /// <returns>true, если запись найдена и операция выполнена.</returns>
    public Task<bool> UpdateAsync(ItemCategory category);

    /// <summary>Удаляет категорию.</summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <returns>true, если запись найдена и операция выполнена.</returns>
    public Task<bool> DeleteAsync(int id);

    /// <summary>Проверяет, есть ли изделия указанной категории.</summary>
    /// <param name="categoryId">Идентификатор категории.</param>
    public Task<bool> HasItemsForCategoryAsync(int categoryId);
}
