using DryCleaning.Contracts.Dto;

namespace DryCleaning.Contracts.Interfaces;

/// <summary>Операции сервиса изделий.</summary>
public interface IItemService
{
    /// <summary>Возвращает список изделий.</summary>
    public Task<IReadOnlyList<ItemDto>> GetAllAsync();

    /// <summary>Возвращает изделия указанной категории.</summary>
    /// <param name="categoryId">Идентификатор категории.</param>
    /// <returns>Результат запроса или null, если соответствующие данные отсутствуют.</returns>
    public Task<IReadOnlyList<ItemDto>?> GetByCategoryIdAsync(int categoryId);

    /// <summary>Возвращает изделие по идентификатору.</summary>
    /// <param name="id">Идентификатор изделия.</param>
    /// <returns>Результат запроса или null, если соответствующие данные отсутствуют.</returns>
    public Task<ItemDto?> GetByIdAsync(int id);

    /// <summary>Добавляет изделие.</summary>
    /// <param name="item">Данные изделия.</param>
    public Task<ItemDto> AddAsync(ItemEditDto item);

    /// <summary>Обновляет данные изделия.</summary>
    /// <param name="id">Идентификатор изделия.</param>
    /// <param name="item">Данные изделия.</param>
    /// <returns>true, если запись найдена и операция выполнена.</returns>
    public Task<bool> UpdateAsync(int id, ItemEditDto item);

    /// <summary>Удаляет изделие.</summary>
    /// <param name="id">Идентификатор изделия.</param>
    /// <returns>true, если запись найдена и операция выполнена.</returns>
    public Task<bool> DeleteAsync(int id);
}
