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
    TimeProvider clock) : IGymService
{
    /// <inheritdoc />
    public Task<IReadOnlyList<GymDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        gymRepository.QueryAsync(gyms => gyms.Select(gym => ToDto(gym)), cancellationToken);

    /// <inheritdoc />
    public async Task<GymDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var gym = await gymRepository.GetByIdAsync(id, cancellationToken);
        return gym is null ? null : ToDto(gym);
    }

    /// <inheritdoc />
    public async Task<bool?> IsAvailableAsync(int gymId, CancellationToken cancellationToken = default)
    {
        if (!await gymRepository.AnyAsync(gym => gym.Id == gymId, cancellationToken))
        {
            return null;
        }

        var now = DateTime.SpecifyKind(clock.GetLocalNow().DateTime, DateTimeKind.Unspecified);

        return !await sessionRepository.AnyAsync(session =>
            session.Gym.Id == gymId &&
            session.StartsAt <= now &&
            now < (session.EndsAt ?? session.StartsAt.AddHours(1)), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<GymDto> CreateAsync(CreateGymDto dto, CancellationToken cancellationToken = default)
    {
        Validate(dto);

        var gym = new Gym
        {
            Name = dto.Name.Trim()
        };
        return ToDto(await gymRepository.AddAsync(gym, cancellationToken));
    }

    /// <inheritdoc />
    public Task<bool> UpdateAsync(int id, CreateGymDto dto, CancellationToken cancellationToken = default)
    {
        Validate(dto);

        var gym = new Gym
        {
            Name = dto.Name.Trim()
        };

        return gymRepository.UpdateAsync(id, gym, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        gymRepository.DeleteAsync(id, cancellationToken);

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
