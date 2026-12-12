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
    /// <returns>Список всех специализаций.</returns>
    public IReadOnlyList<SpecializationDto> GetAll();

    /// <summary>
    /// Получить специализацию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор специализации.</param>
    /// <returns>Данные специализации или null, если специализация не найдена.</returns>
    public SpecializationDto? GetById(int id);

    /// <summary>
    /// Создать новую специализацию.
    /// </summary>
    /// <param name="dto">Данные для создания специализации.</param>
    /// <returns>Созданная специализация.</returns>
    public SpecializationDto Create(CreateSpecializationDto dto);

    /// <summary>
    /// Обновить специализацию.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой специализации.</param>
    /// <param name="dto">Новые данные специализации.</param>
    /// <returns>true, если специализация успешно обновлена, иначе false.</returns>
    public bool Update(int id, CreateSpecializationDto dto);

    /// <summary>
    /// Удалить специализацию.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой специализации.</param>
    /// <returns>true, если специализация удалена, иначе false.</returns>
    public bool Delete(int id);
}
