
using FitnessClub.Domain.Entities;

namespace FitnessClub.Infrastructure.InMemory.Repositories;

/// <summary>
/// Репозиторий залов фитнес-клуба.
/// </summary>
/// <param name="store">Хранилище текущих данных фитнес-клуба.</param>
public class GymRepository(FitnessClubStore store)
    : InMemoryRepository<Gym>(
        store.Gyms,
        store.SyncRoot,
        gym => gym.Id,
        (gym, id) => gym.Id = id)
{
    /// <summary>
    /// Обновить информацию о зале.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="gym">Новые данные сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true если запись обновлена, false если запись отсутствует.</returns>
    public override Task<bool> UpdateAsync(int id, Gym gym, CancellationToken cancellationToken = default)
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

            existing.Name = gym.Name;

            return Task.FromResult(true);
        }
    }

    /// <summary>
    /// Удалить зал, если в нём нет записей на занятия.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true если запись удалена, false если запись отсутствует.</returns>
    public override Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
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

            if (store.TrainingSessions.Any(
                session => session.Gym.Id == id))
            {
                throw new InvalidOperationException(
                    "Нельзя удалить зал, в котором есть записи на занятия.");
            }

            return Task.FromResult(Items.Remove(existing));
        }
    }
}
