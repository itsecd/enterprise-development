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
    /// <returns>Список всех залов.</returns>
    public IReadOnlyList<GymDto> GetAll();

    /// <summary>
    /// Получить зал по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор зала.</param>
    /// <returns>Данные зала или null, если зал не найден.</returns>
    public GymDto? GetById(int id);

    /// <summary>
    /// Проверить доступность зала.
    /// </summary>
    /// <param name="gymId">Идентификатор проверяемого зала.</param>
    /// <returns>true, если зал свободен, false, если занят, null, если зал не найден.</returns>
    public bool? IsAvailable(int gymId);

    /// <summary>
    /// Создать зал.
    /// </summary>
    /// <param name="dto">Данные для создания зала.</param>
    /// <returns>Созданный зал.</returns>
    public GymDto Create(CreateGymDto dto);

    /// <summary>
    /// Обновить зал.
    /// </summary>
    /// <param name="id">Идентификатор обновляемого зала.</param>
    /// <param name="dto">Новые данные зала.</param>
    /// <returns>true, если зал успешно обновлён, иначе false.</returns>
    public bool Update(int id, CreateGymDto dto);

    /// <summary>
    /// Удалить зал.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого зала.</param>
    /// <returns>true, если зал удалён, иначе false.</returns>
    public bool Delete(int id);
}
