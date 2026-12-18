using FitnessClub.Contracts.Dtos.Gyms;

namespace FitnessClub.Application.Services;

/// <summary>
/// Операции с залами фитнес-клуба.
/// </summary>
public interface IGymService
{
    /// <summary>
    /// Получить все залы.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список всех залов.</returns>
    public Task<IReadOnlyList<GymDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Получить зал по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор зала.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Данные зала или null, если зал не найден.</returns>
    public Task<GymDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверить доступность зала.
    /// </summary>
    /// <param name="gymId">Идентификатор проверяемого зала.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true, если зал свободен, false, если занят, null, если зал не найден.</returns>
    public Task<bool?> IsAvailableAsync(int gymId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Создать зал.
    /// </summary>
    /// <param name="dto">Данные для создания зала.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Созданный зал.</returns>
    public Task<GymDto> CreateAsync(CreateGymDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновить зал.
    /// </summary>
    /// <param name="id">Идентификатор обновляемого зала.</param>
    /// <param name="dto">Новые данные зала.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true, если зал успешно обновлён, иначе false.</returns>
    public Task<bool> UpdateAsync(int id, CreateGymDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удалить зал.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого зала.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true, если зал удалён, иначе false.</returns>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
