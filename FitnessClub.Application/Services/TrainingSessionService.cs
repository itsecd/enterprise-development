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
    public IReadOnlyList<TrainingSessionDto> GetAll() =>
        [.. sessionRepository.Query().Select(_toDto)];

    /// <inheritdoc />
    public TrainingSessionDto? GetById(int id)
    {
        return sessionRepository.Query().Where(session => session.Id == id).Select(_toDto).SingleOrDefault();
    }

    /// <inheritdoc />
    public IReadOnlyList<TrainingSessionDto>? GetCurrentMonthByGym(int gymId)
    {
        if (!gymRepository.Query().Any(gym => gym.Id == gymId))
        {
            return null;
        }

        var today = clock.GetLocalNow().DateTime;
        var start = new DateTime(today.Year, today.Month, 1);
        var end = start.AddMonths(1);

        return [.. sessionRepository.Query()
            .Where(session =>
                session.Gym.Id == gymId &&
                session.StartsAt >= start && session.StartsAt < end)
            .OrderBy(session => session.StartsAt)
            .Select(_toDto)];
    }

    /// <inheritdoc />
    public TrainingSessionDto Create(CreateTrainingSessionDto dto)
    {
        Validate(dto);

        var session = new TrainingSession
        {
            Client = GetClient(dto.ClientId),
            Trainer = GetTrainer(dto.TrainerId),
            Gym = GetGym(dto.GymId),
            StartsAt = ToClubTime(dto.StartsAt),
            EndsAt = dto.EndsAt is DateTime end ? ToClubTime(end) : null,
            IsTrial = dto.IsTrial
        };

        sessionRepository.Add(session);
        return GetById(session.Id)!;
    }

    /// <inheritdoc />
    public bool Update(int id, CreateTrainingSessionDto dto)
    {
        Validate(dto);

        var session = new TrainingSession
        {
            Client = GetClient(dto.ClientId),
            Trainer = GetTrainer(dto.TrainerId),
            Gym = GetGym(dto.GymId),
            StartsAt = ToClubTime(dto.StartsAt),
            EndsAt = dto.EndsAt is DateTime end ? ToClubTime(end) : null,
            IsTrial = dto.IsTrial
        };

        return sessionRepository.Update(id, session);
    }

    /// <inheritdoc />
    public bool Delete(int id) => sessionRepository.Delete(id);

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
    /// <returns>Найденный клиент.</returns>
    private Client GetClient(int id) =>
        clientRepository.GetById(id)
        ?? throw new ValidationException(
            "Клиент с указанным ID не найден.");

    /// <summary>
    /// Получить тренера по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор тренера.</param>
    /// <returns>Найденный тренер.</returns>
    private Trainer GetTrainer(int id) =>
        trainerRepository.GetById(id)
        ?? throw new ValidationException(
            "Тренер с указанным ID не найден.");

    /// <summary>
    /// Получить зал по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор зала.</param>
    /// <returns>Найденный зал.</returns>
    private Gym GetGym(int id) =>
        gymRepository.GetById(id)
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
