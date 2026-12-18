using FitnessClub.Contracts.Dtos.Specializations;

namespace FitnessClub.Application.Services;

/// <summary>
/// Операции со специализациями.
/// </summary>
public interface ISpecializationService
{
    /// <summary>
    /// Получить все специализации.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список всех специализаций.</returns>
    public Task<IReadOnlyList<SpecializationDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Получить специализацию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор специализации.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Данные специализации или null, если специализация не найдена.</returns>
    public Task<SpecializationDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Создать новую специализацию.
    /// </summary>
    /// <param name="dto">Данные для создания специализации.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Созданная специализация.</returns>
    public Task<SpecializationDto> CreateAsync(
        CreateSpecializationDto dto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновить специализацию.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой специализации.</param>
    /// <param name="dto">Новые данные специализации.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true, если специализация успешно обновлена, иначе false.</returns>
    public Task<bool> UpdateAsync(int id, CreateSpecializationDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удалить специализацию.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой специализации.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true, если специализация удалена, иначе false.</returns>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
