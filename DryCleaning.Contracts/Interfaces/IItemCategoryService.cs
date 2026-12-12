using DryCleaning.Contracts.Dto;

namespace DryCleaning.Contracts.Interfaces;

/// <summary>Операции сервиса категорий изделий.</summary>
public interface IItemCategoryService
{
    /// <summary>Возвращает список категорий изделий.</summary>
    public Task<IReadOnlyList<ItemCategoryDto>> GetAllAsync();

    /// <summary>Возвращает категорию по идентификатору.</summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <returns>Результат запроса или null, если соответствующие данные отсутствуют.</returns>
    public Task<ItemCategoryDto?> GetByIdAsync(int id);

    /// <summary>Добавляет категорию.</summary>
    /// <param name="category">Данные категории.</param>
    public Task<ItemCategoryDto> AddAsync(ItemCategoryEditDto category);

    /// <summary>Обновляет данные категории.</summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <param name="category">Данные категории.</param>
    /// <returns>true, если запись найдена и операция выполнена.</returns>
    public Task<bool> UpdateAsync(int id, ItemCategoryEditDto category);

    /// <summary>Удаляет категорию.</summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <returns>true, если запись найдена и операция выполнена.</returns>
    public Task<bool> DeleteAsync(int id);

    /// <summary>Возвращает до пяти наиболее и наименее популярных категорий за год до указанной даты.</summary>
    /// <param name="end">Конец периода исключительно.</param>
    public Task<CategoryPopularityDto> GetPopularityAsync(DateTime end);
}
