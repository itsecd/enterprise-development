namespace FoodDelivery.Application.Contracts;

/// <summary>
/// Базовый контракт CRUD-сервиса прикладного слоя.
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
    /// Создаёт новую сущность на основе переданных данных.
    /// </summary>
    /// <param name="dto">Входные данные для создания сущности.</param>
    /// <returns>Созданный объект передачи данных с присвоенным идентификатором.</returns>
    public TDto Create(TCreateUpdateDto dto);

    /// <summary>
    /// Возвращает сущность по её идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <returns>Найденный объект передачи данных.</returns>
    public TDto Get(TKey id);

    /// <summary>
    /// Возвращает список всех сущностей.
    /// </summary>
    /// <returns>Коллекция всех объектов передачи данных.</returns>
    public IReadOnlyList<TDto> GetAll();

    /// <summary>
    /// Обновляет существующую сущность по её идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="dto">Новые данные сущности.</param>
    /// <returns>Обновлённый объект передачи данных.</returns>
    public TDto Update(TKey id, TCreateUpdateDto dto);

    /// <summary>
    /// Удаляет сущность по её идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    public void Delete(TKey id);
}
