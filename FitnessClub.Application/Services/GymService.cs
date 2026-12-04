using System.ComponentModel.DataAnnotations;
using FitnessClub.Contracts.Dtos.Gyms;
using FitnessClub.Domain.Entities;
using FitnessClub.Domain.Interfaces;

namespace FitnessClub.Application.Services;

/// <summary>
/// Сервис для работы с залами фитнес-клуба.
/// </summary>
/// <param name="gymRepository">Репозиторий для работы с залами.</param>
/// <param name="sessionRepository">Репозиторий для работы с занятиями.</param>
/// <param name="clock">Часы для проверки доступности зала.</param>
public class GymService(
    IRepository<Gym> gymRepository,
    IRepository<TrainingSession> sessionRepository,
    TimeProvider clock)
{
    /// <summary>
    /// Получить все залы.
    /// </summary>
    /// <returns>Список всех залов.</returns>
    public IReadOnlyList<GymDto> GetAll() => [.. gymRepository.Query().Select(gym => ToDto(gym))];

    /// <summary>
    /// Получить зал по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор зала.</param>
    /// <returns>Данные зала или null если зал не найден.</returns>
    public GymDto? GetById(int id)
    {
        var gym = gymRepository.GetById(id);

        return gym is null ? null : ToDto(gym);
    }

    /// <summary>
    /// Проверить доступность зала.
    /// </summary>
    /// <param name="gymId">Идентификатор проверяемого зала.</param>
    /// <returns>true если зал свободен, false если занят, null если зал не найден.</returns>
    public bool? IsAvailable(int gymId)
    {
        if (!gymRepository.Query().Any(gym => gym.Id == gymId))
        {
            return null;
        }

        var now = DateTime.SpecifyKind(clock.GetLocalNow().DateTime, DateTimeKind.Unspecified);

        return !sessionRepository.Query().Any(session =>
            session.Gym.Id == gymId &&
            session.StartsAt <= now &&
            now < (session.EndsAt ?? session.StartsAt.AddHours(1)));
    }

    /// <summary>
    /// Создать зал.
    /// </summary>
    /// <param name="dto">Данные для создания зала.</param>
    /// <returns>Созданный зал.</returns>
    public GymDto Create(CreateGymDto dto)
    {
        Validate(dto);

        var gym = new Gym
        {
            Name = dto.Name.Trim()
        };

        return ToDto(gymRepository.Add(gym));
    }

    /// <summary>
    /// Обновить зал.
    /// </summary>
    /// <param name="id">Идентификатор обновляемого зала.</param>
    /// <param name="dto">Новые данные зала.</param>
    /// <returns>true если зал успешно обновлён, иначе false.</returns>
    public bool Update(int id, CreateGymDto dto)
    {
        Validate(dto);

        var gym = new Gym
        {
            Name = dto.Name.Trim()
        };

        return gymRepository.Update(id, gym);
    }

    /// <summary>
    /// Удалить зал.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого зала.</param>
    /// <returns>true если зал удалён, иначе false.</returns>
    public bool Delete(int id) => gymRepository.Delete(id);

    /// <summary>
    /// Проверить данные зала.
    /// </summary>
    /// <param name="dto">Данные зала для проверки.</param>
    private static void Validate(CreateGymDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ValidationException(
                "Название зала не может быть пустым.");
        }
    }

    /// <summary>
    /// Преобразовать сущность в DTO.
    /// </summary>
    /// <param name="gym">Сущность зала.</param>
    /// <returns>DTO зала.</returns>
    private static GymDto ToDto(Gym gym) =>
        new(gym.Id, gym.Name);
}
