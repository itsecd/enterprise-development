using System.ComponentModel.DataAnnotations;
using FitnessClub.Contracts.Dtos.Specializations;
using FitnessClub.Domain.Entities;
using FitnessClub.Domain.Interfaces;

namespace FitnessClub.Application.Services;

/// <summary>
/// Сервис для работы со специализациями.
/// </summary>
/// <param name="repository">Репозиторий для работы со специализациями.</param>
public class SpecializationService(IRepository<Specialization> repository) : ISpecializationService
{
    /// <inheritdoc />
    public IReadOnlyList<SpecializationDto> GetAll() => [.. repository.Query().Select(ToDto)];

    /// <inheritdoc />
    public SpecializationDto? GetById(int id)
    {
        var specialization = repository.GetById(id);

        return specialization is null
            ? null
            : ToDto(specialization);
    }

    /// <inheritdoc />
    public SpecializationDto Create(CreateSpecializationDto dto)
    {
        Validate(dto);

        var specialization = new Specialization
        {
            Name = dto.Name.Trim()
        };

        return ToDto(repository.Add(specialization));
    }

    /// <inheritdoc />
    public bool Update(int id, CreateSpecializationDto dto)
    {
        Validate(dto);

        var specialization = new Specialization
        {
            Name = dto.Name.Trim()
        };

        return repository.Update(id, specialization);
    }

    /// <inheritdoc />
    public bool Delete(int id) => repository.Delete(id);

    /// <summary>
    /// Проверить название специализации.
    /// </summary>
    /// <param name="dto">Данные специализации для проверки.</param>
    private static void Validate(CreateSpecializationDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ValidationException(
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
