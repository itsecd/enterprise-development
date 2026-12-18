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
    public Task<IReadOnlyList<SpecializationDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.QueryAsync(items => items.Select(item => ToDto(item)), cancellationToken);

    /// <inheritdoc />
    public async Task<SpecializationDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var specialization = await repository.GetByIdAsync(id, cancellationToken);
        return specialization is null ? null : ToDto(specialization);
    }

    /// <inheritdoc />
    public async Task<SpecializationDto> CreateAsync(
        CreateSpecializationDto dto,
        CancellationToken cancellationToken = default)
    {
        Validate(dto);

        var specialization = new Specialization
        {
            Name = dto.Name.Trim()
        };
        return ToDto(await repository.AddAsync(specialization, cancellationToken));
    }

    /// <inheritdoc />
    public Task<bool> UpdateAsync(
        int id,
        CreateSpecializationDto dto,
        CancellationToken cancellationToken = default)
    {
        Validate(dto);

        var specialization = new Specialization
        {
            Name = dto.Name.Trim()
        };

        return repository.UpdateAsync(id, specialization, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        repository.DeleteAsync(id, cancellationToken);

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
