namespace FoodDelivery.Application.Contracts;

/// <summary>
/// Базовый асинхронный контракт CRUD-сервиса прикладного слоя.
/// </summary>
/// <typeparam name="TDto">Тип выходного DTO сущности.</typeparam>
/// <typeparam name="TCreateUpdateDto">Тип входного DTO для создания и обновления сущности.</typeparam>
/// <typeparam name="TKey">Тип идентификатора сущности.</typeparam>
public interface IApplicationService<TDto, TCreateUpdateDto, TKey>
    where TDto : class
    where TCreateUpdateDto : class
    where TKey : struct
{
    /// <summary>
    /// Асинхронно создаёт новую сущность на основе переданных данных.
    /// </summary>
    /// <param name="dto">Входные данные для создания сущности.</param>
    /// <returns>Созданный объект передачи данных с присвоенным идентификатором.</returns>
    public Task<TDto> CreateAsync(TCreateUpdateDto dto);

    /// <summary>
    /// Асинхронно возвращает сущность по её идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <returns>Найденный объект передачи данных.</returns>
    public Task<TDto> GetAsync(TKey id);

    /// <summary>
    /// Асинхронно возвращает список всех сущностей.
    /// </summary>
    /// <returns>Коллекция всех объектов передачи данных.</returns>
    public Task<IReadOnlyList<TDto>> GetAllAsync();

    /// <summary>
    /// Асинхронно обновляет существующую сущность по её идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="dto">Новые данные сущности.</param>
    /// <returns>Обновлённый объект передачи данных.</returns>
    public Task<TDto> UpdateAsync(TKey id, TCreateUpdateDto dto);

    /// <summary>
    /// Асинхронно удаляет сущность по её идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    /// <returns>Задача, представляющая асинхронную операцию удаления.</returns>
    public Task DeleteAsync(TKey id);
}
