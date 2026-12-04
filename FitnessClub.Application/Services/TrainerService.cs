
using FitnessClub.Contracts.Dtos.Trainers;
using FitnessClub.Domain.Entities;
using FitnessClub.Domain.Interfaces;

namespace FitnessClub.Application.Services;

/// <summary>
/// Сервис для работы с тренерами.
/// </summary>
/// <param name="trainerRepository">Репозиторий для работы с тренерами.</param>
/// <param name="specializationRepository">Репозиторий для работы со специализациями.</param>
/// <param name="sessionRepository">Репозиторий для работы с занятиями.</param>
public class TrainerService(
    IRepository<Trainer> trainerRepository,
    IRepository<Specialization> specializationRepository,
    IRepository<TrainingSession> sessionRepository)
{
    /// <summary>
    /// Получить всех тренеров.
    /// </summary>
    /// <returns>Список всех тренеров.</returns>
    public IReadOnlyList<TrainerDto> GetAll() =>
        [.. trainerRepository.GetAll().Select(trainer => ToDto(trainer))];

    /// <summary>
    /// Получить тренера по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор тренера.</param>
    /// <returns>Данные тренера или null, если тренер не найден.</returns>
    public TrainerDto? GetById(int id)
    {
        var trainer = trainerRepository.GetById(id);
        return trainer is null ? null : ToDto(trainer);
    }

    /// <summary>
    /// Получить тренеров со стажем не менее 5 лет.
    /// </summary>
    /// <returns>Список тренеров со стажем не менее 5 лет.</returns>
    public IReadOnlyList<TrainerDto> GetExperienced()
    {
        return [.. trainerRepository.GetAll()
            .Where(trainer => trainer.WorkExperience >= 5)
            .Select(trainer => ToDto(trainer))];
    }

    /// <summary>
    /// Получить пять самых популярных тренеров.
    /// </summary>
    /// <returns>Список пяти самых популярных тренеров с количеством проведённых тренировок.</returns>
    public IReadOnlyList<TrainerDto> GetTopFive()
    {
        var trainerCounts = sessionRepository.GetAll()
            .GroupBy(session => session.Trainer.Id)
            .Select(group => new
            {
                TrainerId = group.Key,
                TrainingCount = group.Count()
            })
            .OrderByDescending(group => group.TrainingCount)
            .ThenBy(group => group.TrainerId)
            .Take(5);

        return [.. trainerCounts
            .Select(item => (Trainer: trainerRepository.GetById(item.TrainerId), item.TrainingCount))
            .Where(item => item.Trainer is not null)
            .Select(item => ToDtoWithTrainingCount(item.Trainer!, item.TrainingCount))];
    }

    /// <summary>
    /// Создать нового тренера.
    /// </summary>
    /// <param name="dto">Данные для создания тренера.</param>
    /// <returns>Созданный тренер.</returns>
    public TrainerDto Create(CreateTrainerDto dto)
    {
        Validate(dto);
        CheckPassport(dto.PassportNumber);

        var specialization = GetSpecialization(dto.SpecializationId);
        var trainer = ToEntity(dto, specialization);

        return ToDto(trainerRepository.Add(trainer));
    }

    /// <summary>
    /// Обновить информацию о тренере.
    /// </summary>
    /// <param name="id">Идентификатор обновляемого тренера.</param>
    /// <param name="dto">Новые данные тренера.</param>
    /// <returns>true, если тренер успешно обновлён, иначе false.</returns>
    public bool Update(int id, CreateTrainerDto dto)
    {
        if (trainerRepository.GetById(id) is null)
        {
            return false;
        }

        Validate(dto);
        CheckPassport(dto.PassportNumber, id);

        var specialization = GetSpecialization(dto.SpecializationId);
        var trainer = ToEntity(dto, specialization);

        return trainerRepository.Update(id, trainer);
    }

    /// <summary>
    /// Удалить тренера.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого тренера.</param>
    /// <returns>true, если тренер удалён, иначе false.</returns>
    public bool Delete(int id) => trainerRepository.Delete(id);

    /// <summary>
    /// Проверить данные тренера.
    /// </summary>
    /// <param name="dto">Данные тренера для проверки.</param>
    private static void Validate(CreateTrainerDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.PassportNumber) ||
            string.IsNullOrWhiteSpace(dto.FullName))
        {
            throw new ArgumentException(
                "Паспорт и ФИО тренера обязательны.");
        }

        if (!Enum.IsDefined(dto.Gender))
        {
            throw new ArgumentException(
                "Некорректное значение пола.");
        }

        if (dto.BirthDate == default ||
            dto.BirthDate >= DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ArgumentException(
                "Некорректная дата рождения.");
        }

        if (dto.WorkExperience < 0)
        {
            throw new ArgumentException(
                "Стаж работы не может быть отрицательным.");
        }
    }

    /// <summary>
    /// Проверить уникальность номера паспорта.
    /// </summary>
    /// <param name="passportNumber">Номер паспорта тренера.</param>
    /// <param name="currentId">Идентификатор текущего тренера при обновлении.</param>
    private void CheckPassport(string passportNumber, int? currentId = null)
    {
        if (trainerRepository.GetAll().Any(trainer =>
            trainer.PassportNumber == passportNumber &&
            trainer.Id != currentId))
        {
            throw new InvalidOperationException(
                "Тренер с таким номером паспорта уже существует.");
        }
    }

    /// <summary>
    /// Найти специализацию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор специализации.</param>
    /// <returns>Найденная специализация.</returns>
    private Specialization GetSpecialization(int id)
    {
        return specializationRepository.GetById(id)
            ?? throw new ArgumentException(
                "Указанная специализация не найдена.");
    }

    /// <summary>
    /// Преобразовать DTO в сущность.
    /// </summary>
    /// <param name="dto">Данные тренера.</param>
    /// <param name="specialization">Специализация тренера.</param>
    /// <returns>Сущность тренера.</returns>
    private static Trainer ToEntity(
        CreateTrainerDto dto,
        Specialization specialization) => new()
        {
            PassportNumber = dto.PassportNumber,
            FullName = dto.FullName,
            Gender = dto.Gender,
            BirthDate = dto.BirthDate,
            Specialization = specialization,
            WorkExperience = dto.WorkExperience
        };

    /// <summary>
    /// Преобразовать сущность в DTO.
    /// </summary>
    /// <param name="trainer">Сущность тренера.</param>
    /// <returns>DTO тренера с количеством проведённых тренировок.</returns>
    private TrainerDto ToDto(Trainer trainer) =>
        ToDtoWithTrainingCount(trainer, sessionRepository.GetAll().Count(session => session.Trainer.Id == trainer.Id));

    /// <summary>
    /// Преобразовать сущность в DTO с указанием количества тренировок.
    /// </summary>
    /// <param name="trainer">Сущность тренера.</param>
    /// <param name="trainingCount">Количество проведённых тренировок.</param>
    /// <returns>DTO тренера с количеством проведённых тренировок.</returns>
    private static TrainerDto ToDtoWithTrainingCount(Trainer trainer, int trainingCount) => new(
        trainer.Id,
        trainer.PassportNumber,
        trainer.FullName,
        trainer.Gender,
        trainer.BirthDate,
        trainer.Specialization.Id,
        trainer.Specialization.Name,
        trainer.WorkExperience,
        trainingCount);
}
