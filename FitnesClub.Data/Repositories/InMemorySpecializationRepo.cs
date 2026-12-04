using FitnesClub.Domain.Entities;
using FitnesClub.Domain.Interfaces;
using FitnesClub.Data.Data;

namespace FitnesClub.Data.Repositories;

/// <summary>
/// Репозиторий для хранения и управления специализациями тренеров в оперативной памяти.
/// </summary>
public class InMemorySpecializationRepo : IRepository<Specialization, Guid>
{
    private readonly List<Specialization> _specializations = [.. DataSeeder.Specializations];

    /// <inheritdoc />
    public Task CreateAsync(Specialization specialization)
    {
        if (specialization.Id == Guid.Empty)
        {
            specialization.Id = Guid.NewGuid();
        }

        _specializations.Add(specialization);

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<Specialization?> ReadAsync(Guid id)
    {
        var specialization = _specializations.FirstOrDefault(s => s.Id == id);
        return Task.FromResult(specialization);
    }

    /// <inheritdoc />
    public Task<List<Specialization>> ReadAllAsync()
    {
        List<Specialization> specializations =  [.. _specializations];
        return Task.FromResult(specializations);
    }

    /// <inheritdoc />
    public Task UpdateAsync(Specialization updatedSpecialization)
    {
        var index = _specializations.FindIndex(s => s.Id == updatedSpecialization.Id);
        if (index != -1)
        {
            _specializations[index] = updatedSpecialization;
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task DeleteAsync(Guid id)
    {
        _specializations.RemoveAll(s => s.Id == id);

        return Task.CompletedTask;
    }
}