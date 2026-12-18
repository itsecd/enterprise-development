
using FitnessClub.Domain.Entities;

namespace FitnessClub.Infrastructure.InMemory.Repositories;

/// <summary>
/// Репозиторий записей клиентов на персональные занятия.
/// </summary>
/// <param name="store">Хранилище текущих данных фитнес-клуба.</param>
public class TrainingSessionRepository(FitnessClubStore store)
    : InMemoryRepository<TrainingSession>(
        store.TrainingSessions,
        store.SyncRoot,
        session => session.Id,
        (session, id) => session.Id = id)
{
    /// <summary>
    /// Обновить запись на занятие.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="session">Новые данные сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true если запись обновлена, false если запись отсутствует.</returns>
    public override Task<bool> UpdateAsync(
        int id,
        TrainingSession session,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (SyncRoot)
        {
            var existing = Items.FirstOrDefault(
                item => item.Id == id);

            if (existing is null)
            {
                return Task.FromResult(false);
            }

            var client = store.Clients.FirstOrDefault(
                c => c.Id == session.Client.Id)
                ?? throw new ArgumentException("Клиент не найден.");

            var trainer = store.Trainers.FirstOrDefault(
                t => t.Id == session.Trainer.Id)
                ?? throw new ArgumentException("Тренер не найден.");

            var gym = store.Gyms.FirstOrDefault(
                g => g.Id == session.Gym.Id)
                ?? throw new ArgumentException("Зал не найден.");

            if (session.EndsAt.HasValue &&
                session.EndsAt.Value <= session.StartsAt)
            {
                throw new ArgumentException(
                    "Время окончания занятия должно быть позже начала.");
            }

            existing.Client = client;
            existing.Trainer = trainer;
            existing.Gym = gym;
            existing.StartsAt = session.StartsAt;
            existing.EndsAt = session.EndsAt;
            existing.IsTrial = session.IsTrial;

            return Task.FromResult(true);
        }
    }
}
