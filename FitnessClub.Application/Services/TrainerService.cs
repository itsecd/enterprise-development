using System.Linq.Expressions;
using System.ComponentModel.DataAnnotations;
using FitnessClub.Contracts.Dtos.Trainers;
using FitnessClub.Domain.Entities;
using FitnessClub.Domain.Interfaces;

namespace FitnessClub.Application.Services;

/// <summary>
/// Сервис для работы с тренерами.
/// </summary>
/// <param name="trainerRepository">Репозиторий для работы с тренерами.</param>
/// <param name="specializationRepository">Репозиторий для работы со специализациями.</param>
/// <param name="clock">Часы фитнес-клуба.</param>
public class TrainerService(
    IRepository<Trainer> trainerRepository,
    IRepository<Specialization> specializationRepository,
    TimeProvider clock)
{
    /// <summary>
    /// Получить всех тренеров.
    /// </summary>
    /// <returns>Список всех тренеров.</returns>
    public IReadOnlyList<TrainerDto> GetAll() =>
        [.. trainerRepository.Query().Select(ToDto)];

    /// <summary>
    /// Получить тренера по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор тренера.</param>
    /// <returns>Данные тренера или null, если тренер не найден.</returns>
    public TrainerDto? GetById(int id)
    {
        return trainerRepository.Query().Where(trainer => trainer.Id == id).Select(ToDto).SingleOrDefault();
    }

    /// <summary>
    /// Получить тренеров со стажем не менее 5 лет.
    /// </summary>
    /// <returns>Список тренеров со стажем не менее 5 лет.</returns>
    public IReadOnlyList<TrainerDto> GetExperienced()
    {
        return [.. trainerRepository.Query()
            .Where(trainer => trainer.WorkExperience >= 5)
            .Select(ToDto)];
    }

    /// <summary>
    /// Получить пять самых популярных тренеров.
    /// </summary>
    /// <returns>Список пяти самых популярных тренеров с количеством проведённых тренировок.</returns>
    public IReadOnlyList<TrainerDto> GetTopFive()
    {
        return [.. trainerRepository.Query()
            .Where(trainer => trainer.TrainingSessions.Any())
            .OrderByDescending(trainer => trainer.TrainingSessions.Count)
            .ThenBy(trainer => trainer.Id)
            .Take(5)
            .Select(ToDto)];
    }

    /// <summary>
    /// Создать нового тренера.
    /// </summary>
    /// <param name="dto">Данные для создания тренера.</param>
    /// <returns>Созданный тренер.</returns>
    public TrainerDto Create(CreateTrainerDto dto)
    {
        Validate(dto);

        var specialization = GetSpecialization(dto.SpecializationId);
        var trainer = ToEntity(dto, specialization);

        trainerRepository.Add(trainer);
        return GetById(trainer.Id)!;
    }

    /// <summary>
    /// Обновить информацию о тренере.
    /// </summary>
    /// <param name="id">Идентификатор обновляемого тренера.</param>
    /// <param name="dto">Новые данные тренера.</param>
    /// <returns>true если тренер успешно обновлён, иначе false.</returns>
    public bool Update(int id, CreateTrainerDto dto)
    {
        Validate(dto);

        var specialization = GetSpecialization(dto.SpecializationId);
        var trainer = ToEntity(dto, specialization);

        return trainerRepository.Update(id, trainer);
    }

    /// <summary>
    /// Удалить тренера.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого тренера.</param>
    /// <returns>true если тренер удалён, иначе false.</returns>
    public bool Delete(int id) => trainerRepository.Delete(id);

    /// <summary>
    /// Проверить данные тренера.
    /// </summary>
    /// <param name="dto">Данные тренера для проверки.</param>
    private void Validate(CreateTrainerDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.PassportNumber) ||
            string.IsNullOrWhiteSpace(dto.FullName))
        {
            throw new ValidationException(
                "Паспорт и ФИО тренера обязательны.");
        }

        if (!Enum.IsDefined(dto.Gender))
        {
            throw new ValidationException(
                "Некорректное значение пола.");
        }

        if (dto.BirthDate == default ||
            dto.BirthDate >= DateOnly.FromDateTime(clock.GetLocalNow().DateTime))
        {
            throw new ValidationException(
                "Некорректная дата рождения.");
        }

        if (dto.WorkExperience < 0)
        {
            throw new ValidationException(
                "Стаж работы не может быть отрицательным.");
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
            ?? throw new ValidationException(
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
    private static readonly Expression<Func<Trainer, TrainerDto>> ToDto =
        trainer => new(
            trainer.Id,
            trainer.PassportNumber,
            trainer.FullName,
            trainer.Gender,
            trainer.BirthDate,
            trainer.Specialization.Id,
            trainer.Specialization.Name,
            trainer.WorkExperience,
            trainer.TrainingSessions.Count);
}
