using FitnessClub.Domain.Data;
using FitnessClub.Domain.Entities;

namespace FitnessClub.Infrastructure.InMemory.Repositories;

/// <summary>
/// Рабочие коллекции репозиториев, созданные из начальных данных.
/// </summary>
/// <param name="seed">Начальные данные фитнес-клуба.</param>
public sealed class FitnessClubStore(FitnessClubDataSeeder seed)
{
    internal object SyncRoot { get; } = new();
    internal List<Client> Clients { get; } = [.. seed.Clients];
    internal List<Gym> Gyms { get; } = [.. seed.Gyms];
    internal List<Trainer> Trainers { get; } = [.. seed.Trainers];
    internal List<Specialization> Specializations { get; } = [.. seed.Specializations];
    internal List<TrainingSession> TrainingSessions { get; } = [.. seed.TrainingSessions];
}
