
using FitnessClub.Contracts.Dtos.Specializations;
using FitnessClub.Domain.Entities;
using FitnessClub.Domain.Interfaces;

namespace FitnessClub.Application.Services;

/// <summary>
/// Сервис для работы со специализациями.
/// </summary>
/// <param name="repository">Репозиторий для работы со специализациями.</param>
public class SpecializationService(IRepository<Specialization> repository)
{
    /// <summary>
    /// Получить все специализации.
    /// </summary>
    /// <returns>Список всех специализаций.</returns>
    public IReadOnlyList<SpecializationDto> GetAll() => [.. repository.GetAll().Select(ToDto)];

    /// <summary>
    /// Получить специализацию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор специализации.</param>
    /// <returns>Данные специализации или null если специализация не найдена.</returns>
    public SpecializationDto? GetById(int id)
    {
        var specialization = repository.GetById(id);

        return specialization is null
            ? null
            : ToDto(specialization);
    }

    /// <summary>
    /// Создать новую специализацию.
    /// </summary>
    /// <param name="dto">Данные для создания специализации.</param>
    /// <returns>Созданная специализация.</returns>
    public SpecializationDto Create(CreateSpecializationDto dto)
    {
        Validate(dto);

        var specialization = new Specialization
        {
            Name = dto.Name
        };

        return ToDto(repository.Add(specialization));
    }

    /// <summary>
    /// Обновить специализацию.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой специализации.</param>
    /// <param name="dto">Новые данные специализации.</param>
    /// <returns>true если специализация успешно обновлена, иначе false.</returns>
    public bool Update(int id, CreateSpecializationDto dto)
    {
        if (repository.GetById(id) is null)
        {
            return false;
        }

        Validate(dto);

        var specialization = new Specialization
        {
            Name = dto.Name
        };

        return repository.Update(id, specialization);
    }

    /// <summary>
    /// Удалить специализацию.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой специализации.</param>
    /// <returns>true если специализация удалена, иначе false.</returns>
    public bool Delete(int id) => repository.Delete(id);

    /// <summary>
    /// Проверить название специализации.
    /// </summary>
    /// <param name="dto">Данные специализации для проверки.</param>
    private static void Validate(CreateSpecializationDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ArgumentException(
                "Название не может быть пустым.");
        }
    }

    /// <summary>
    /// Преобразовать сущность в DTO.
    /// </summary>
    /// <param name="specialization">Сущность специализации.</param>
    /// <returns>DTO специализации.</returns>
    private static SpecializationDto ToDto(
        Specialization specialization) => new(
            specialization.Id,
            specialization.Name);
}
