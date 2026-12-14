using FitnesClub.Domain.Entities;
using FitnesClub.Domain.Interfaces;
using FitnesClub.Data.Data;

namespace FitnesClub.Data.Repositories;

/// <summary>
/// Репозиторий для хранения и управления данными тренеров в оперативной памяти.
/// </summary>
public class InMemoryTrainerRepo : IRepository<Trainer, Guid>
{
    private readonly List<Trainer> _trainers = [.. DataSeeder.Trainers];

    /// <inheritdoc />
    public Task CreateAsync(Trainer trainer)
    {
        if (trainer.Id == Guid.Empty)
        {
            trainer.Id = Guid.NewGuid();
        }

        _trainers.Add(trainer);

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<List<Trainer>> ReadAllAsync()
    {
        List<Trainer> trainers = [.. _trainers];
        return Task.FromResult(trainers);
    }

    /// <inheritdoc />
    public Task<Trainer?> ReadAsync(Guid id)
    {
        var trainer = _trainers.FirstOrDefault(t => t.Id == id);
        return Task.FromResult(trainer);
    }

    /// <inheritdoc />
    public Task UpdateAsync(Trainer updatedTrainer)
    {
        var index = _trainers.FindIndex(t => t.Id == updatedTrainer.Id);
        if (index != -1)
        {
            _trainers[index] = updatedTrainer;
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task DeleteAsync(Guid id)
    {
        _trainers.RemoveAll(t => t.Id == id);

        return Task.CompletedTask;
    }
}