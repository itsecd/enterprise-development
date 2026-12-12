namespace FoodDelivery.Contracts.Interfaces;

/// <summary>
/// Интерфейс сервиса для выполнения CRUD-операций
/// </summary>
/// <typeparam name="TDto">Тип модели для чтения</typeparam>
/// <typeparam name="TCreateDto">Тип модели для создания и обновления</typeparam>
public interface ICrudService<TDto, TCreateDto>
{
    /// <summary>
    /// Получить список всех элементов
    /// </summary>
    /// <returns>Коллекция элементов</returns>
    public Task<IReadOnlyList<TDto>> GetAllAsync();

    /// <summary>
    /// Получить элемент по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор элемента</param>
    /// <returns>Найденный элемент</returns>
    public Task<TDto?> GetByIdAsync(int id);

    /// <summary>
    /// Создать новый элемент
    /// </summary>
    /// <param name="dto">Данные для создания</param>
    /// <returns>Созданный элемент с присвоенным идентификатором</returns>
    public Task<TDto> CreateAsync(TCreateDto dto);

    /// <summary>
    /// Обновить существующий элемент
    /// </summary>
    /// <param name="id">Идентификатор обновляемого элемента</param>
    /// <param name="dto">Новые данные элемента</param>
    /// <returns>Статус найденного и обновленного элемента</returns>
    public Task<bool> UpdateAsync(int id, TCreateDto dto);

    /// <summary>
    /// Удалить элемент по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор удаляемого элемента</param>
    /// <returns>Статус найденного и удаленного элемента</returns>
    public Task<bool> DeleteAsync(int id);
}