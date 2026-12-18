using System.Linq.Expressions;
using System.ComponentModel.DataAnnotations;
using FitnessClub.Contracts.Dtos.TrainingSessions;
using FitnessClub.Domain.Entities;
using FitnessClub.Domain.Interfaces;

namespace FitnessClub.Application.Services;

/// <summary>
/// Сервис для работы с записями на занятия.
/// </summary>
/// <param name="sessionRepository">Репозиторий для работы с занятиями.</param>
/// <param name="clientRepository">Репозиторий для работы с клиентами.</param>
/// <param name="trainerRepository">Репозиторий для работы с тренерами.</param>
/// <param name="gymRepository">Репозиторий для работы с залами.</param>
/// <param name="clock">Часы фитнес-клуба.</param>
public class TrainingSessionService(
    IRepository<TrainingSession> sessionRepository,
    IRepository<Client> clientRepository,
    IRepository<Trainer> trainerRepository,
    IRepository<Gym> gymRepository,
    TimeProvider clock) : ITrainingSessionService
{
    /// <inheritdoc />
    public Task<IReadOnlyList<TrainingSessionDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        sessionRepository.QueryAsync(sessions => sessions.Select(_toDto), cancellationToken);

    /// <inheritdoc />
    public Task<TrainingSessionDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        sessionRepository.GetByIdAsync(id, _toDto, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<TrainingSessionDto>?> GetCurrentMonthByGymAsync(
        int gymId,
        CancellationToken cancellationToken = default)
    {
        if (!await gymRepository.AnyAsync(gym => gym.Id == gymId, cancellationToken))
        {
            return null;
        }

        var today = clock.GetLocalNow().DateTime;
        var start = new DateTime(today.Year, today.Month, 1);
        var end = start.AddMonths(1);

        return await sessionRepository.QueryAsync(sessions => sessions
            .Where(session =>
                session.Gym.Id == gymId &&
                session.StartsAt >= start && session.StartsAt < end)
            .OrderBy(session => session.StartsAt)
            .Select(_toDto), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<TrainingSessionDto> CreateAsync(
        CreateTrainingSessionDto dto,
        CancellationToken cancellationToken = default)
    {
        var session = await ToEntityAsync(dto, cancellationToken);
        await sessionRepository.AddAsync(session, cancellationToken);
        return (await GetByIdAsync(session.Id, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(
        int id,
        CreateTrainingSessionDto dto,
        CancellationToken cancellationToken = default)
    {
        var session = await ToEntityAsync(dto, cancellationToken);
        return await sessionRepository.UpdateAsync(id, session, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        sessionRepository.DeleteAsync(id, cancellationToken);

    /// <summary>
    /// Проверить данные занятия и получить связанные сущности.
    /// </summary>
    /// <param name="dto">Данные записи на занятие.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Запись на занятие.</returns>
    private async Task<TrainingSession> ToEntityAsync(CreateTrainingSessionDto dto, CancellationToken cancellationToken)
    {
        Validate(dto);

        return new TrainingSession
        {
            Client = await GetClientAsync(dto.ClientId, cancellationToken),
            Trainer = await GetTrainerAsync(dto.TrainerId, cancellationToken),
            Gym = await GetGymAsync(dto.GymId, cancellationToken),
            StartsAt = ToClubTime(dto.StartsAt),
            EndsAt = dto.EndsAt is DateTime end ? ToClubTime(end) : null,
            IsTrial = dto.IsTrial
        };
    }

    /// <summary>
    /// Привести время занятия к местному времени клуба.
    /// </summary>
    /// <param name="value">Время занятия.</param>
    /// <returns>Дата и время занятия по часам клуба.</returns>
    private DateTime ToClubTime(DateTime value) => value.Kind == DateTimeKind.Unspecified
        ? value
        : TimeZoneInfo.ConvertTime(new DateTimeOffset(value), clock.LocalTimeZone).DateTime;

    /// <summary>
    /// Получить клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Найденный клиент.</returns>
    private async Task<Client> GetClientAsync(int id, CancellationToken cancellationToken) =>
        await clientRepository.GetByIdAsync(id, cancellationToken)
        ?? throw new ValidationException(
            "Клиент с указанным ID не найден.");

    /// <summary>
    /// Получить тренера по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор тренера.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Найденный тренер.</returns>
    private async Task<Trainer> GetTrainerAsync(int id, CancellationToken cancellationToken) =>
        await trainerRepository.GetByIdAsync(id, cancellationToken)
        ?? throw new ValidationException(
            "Тренер с указанным ID не найден.");

    /// <summary>
    /// Получить зал по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор зала.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Найденный зал.</returns>
    private async Task<Gym> GetGymAsync(int id, CancellationToken cancellationToken) =>
        await gymRepository.GetByIdAsync(id, cancellationToken)
        ?? throw new ValidationException(
            "Зал с указанным ID не найден.");

    /// <summary>
    /// Проверить корректность данных записи на занятие.
    /// </summary>
    /// <param name="dto">Данные записи для проверки.</param>
    private void Validate(CreateTrainingSessionDto dto)
    {
        if (dto.StartsAt == default)
        {
            throw new ValidationException(
                "Необходимо указать дату и время начала занятия.");
        }

        if (dto.EndsAt.HasValue &&
            ToClubTime(dto.EndsAt.Value) <= ToClubTime(dto.StartsAt))
        {
            throw new ValidationException(
                "Время окончания должно быть позже времени начала.");
        }
    }

    /// <summary>
    /// Преобразовать сущность в DTO.
    /// </summary>
    private static readonly Expression<Func<TrainingSession, TrainingSessionDto>> _toDto =
        session => new(
            session.Id,
            session.Client.Id,
            session.Client.FullName,
            session.Trainer.Id,
            session.Trainer.FullName,
            session.StartsAt,
            session.EndsAt,
            session.Gym.Id,
            session.Gym.Name,
            session.IsTrial);
}
