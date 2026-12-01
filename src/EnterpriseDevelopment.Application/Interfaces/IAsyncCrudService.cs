namespace EnterpriseDevelopment.Application.Interfaces;

/// <summary>
/// Общий интерфейс для асинхронных CRUD-операций
/// </summary>
/// <typeparam name="TDto">Тип DTO сущности</typeparam>
/// <typeparam name="TCreateDto">Тип DTO создания</typeparam>
/// <typeparam name="TUpdateDto">Тип DTO обновления</typeparam>
public interface IAsyncCrudService<TDto, TCreateDto, TUpdateDto>
    where TDto : class
{
    /// <summary>
    /// Асинхронно получает все элементы
    /// </summary>
    /// <returns>Коллекция элементов</returns>
    public Task<List<TDto>> GetAllAsync();

    /// <summary>
    /// Асинхронно получает элемент по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор элемента</param>
    /// <returns>Найденный элемент или null</returns>
    public Task<TDto?> GetByIdAsync(int id);

    /// <summary>
    /// Асинхронно создаёт новый элемент
    /// </summary>
    /// <param name="dto">Данные создаваемого элемента</param>
    /// <returns>Созданный элемент</returns>
    public Task<TDto> CreateAsync(TCreateDto dto);

    /// <summary>
    /// Асинхронно обновляет существующий элемент
    /// </summary>
    /// <param name="id">Идентификатор элемента</param>
    /// <param name="dto">Новые данные элемента</param>
    /// <returns>true, если элемент обновлён, иначе false</returns>
    public Task<bool> UpdateAsync(int id, TUpdateDto dto);

    /// <summary>
    /// Асинхронно удаляет элемент по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор элемента</param>
    /// <returns>true, если элемент существовал, иначе false</returns>
    public Task<bool> DeleteAsync(int id);
}
