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
    TimeProvider clock) : ITrainerService
{
    /// <inheritdoc />
    public Task<IReadOnlyList<TrainerDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        trainerRepository.QueryAsync(trainers => trainers.Select(_toDto), cancellationToken);

    /// <inheritdoc />
    public Task<TrainerDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        trainerRepository.GetByIdAsync(id, _toDto, cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<TrainerDto>> GetExperiencedAsync(CancellationToken cancellationToken = default) =>
        trainerRepository.QueryAsync(trainers => trainers
            .Where(trainer => trainer.WorkExperience >= 5)
            .Select(_toDto), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<PopularTrainerDto>> GetTopFiveAsync(CancellationToken cancellationToken = default) =>
        trainerRepository.QueryAsync(trainers => trainers
            .Where(trainer => trainer.TrainingSessions.Any())
            .OrderByDescending(trainer => trainer.TrainingSessions.Count)
            .ThenBy(trainer => trainer.Id)
            .Take(5)
            .Select(trainer => new PopularTrainerDto(
                new TrainerDto(
                    trainer.Id,
                    trainer.PassportNumber,
                    trainer.FullName,
                    trainer.Gender,
                    trainer.BirthDate,
                    trainer.Specialization.Id,
                    trainer.Specialization.Name,
                    trainer.WorkExperience),
                trainer.TrainingSessions.Count)), cancellationToken);

    /// <inheritdoc />
    public async Task<TrainerDto> CreateAsync(CreateTrainerDto dto, CancellationToken cancellationToken = default)
    {
        Validate(dto);

        var specialization = await GetSpecializationAsync(dto.SpecializationId, cancellationToken);
        var trainer = ToEntity(dto, specialization);

        await trainerRepository.AddAsync(trainer, cancellationToken);
        return (await GetByIdAsync(trainer.Id, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(int id, CreateTrainerDto dto, CancellationToken cancellationToken = default)
    {
        Validate(dto);

        var specialization = await GetSpecializationAsync(dto.SpecializationId, cancellationToken);
        var trainer = ToEntity(dto, specialization);

        return await trainerRepository.UpdateAsync(id, trainer, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        trainerRepository.DeleteAsync(id, cancellationToken);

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
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Найденная специализация.</returns>
    private async Task<Specialization> GetSpecializationAsync(int id, CancellationToken cancellationToken)
    {
        return await specializationRepository.GetByIdAsync(id, cancellationToken)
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
    private static readonly Expression<Func<Trainer, TrainerDto>> _toDto =
        trainer => new(
            trainer.Id,
            trainer.PassportNumber,
            trainer.FullName,
            trainer.Gender,
            trainer.BirthDate,
            trainer.Specialization.Id,
            trainer.Specialization.Name,
            trainer.WorkExperience);
}
