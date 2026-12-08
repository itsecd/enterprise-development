namespace EnterpriseDevelopment.Application.Interfaces;

/// <summary>
/// Общий интерфейс для асинхронных CRUD-операций
/// </summary>
public interface IAsyncCrudService<TDto, TCreateDto, TUpdateDto>
    where TDto : class
{
    Task<List<TDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<TDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<TDto> CreateAsync(TCreateDto dto, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int id, TUpdateDto dto, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
