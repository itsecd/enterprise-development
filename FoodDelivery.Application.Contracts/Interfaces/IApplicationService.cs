namespace FoodDelivery.Application.Contracts.Interfaces;

/// <summary>
/// Интерфейс службы приложения для выполнения CRUD-операций
/// </summary>
public interface IApplicationService<TDto, TCreateUpdateDto, TKey>
    where TDto : class
    where TCreateUpdateDto : class
    where TKey : struct
{
    /// <summary>
    /// Создание новой записи
    /// </summary>
    public Task<TDto> Create(TCreateUpdateDto dto);

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public Task<TDto?> Get(TKey dtoId);

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public Task<IList<TDto>> GetAll();

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public Task<TDto> Update(TCreateUpdateDto dto, TKey dtoId);

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public Task<bool> Delete(TKey dtoId);
}
