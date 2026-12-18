
using FitnessClub.Domain.Entities;

namespace FitnessClub.Infrastructure.InMemory.Repositories;

/// <summary>
/// Репозиторий специализаций тренеров.
/// </summary>
/// <param name="store">Хранилище текущих данных фитнес-клуба.</param>
public class SpecializationRepository(FitnessClubStore store)
    : InMemoryRepository<Specialization>(
        store.Specializations,
        store.SyncRoot,
        specialization => specialization.Id,
        (specialization, id) => specialization.Id = id)
{
    /// <summary>
    /// Обновить специализацию.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="specialization">Новые данные сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true если запись обновлена, false если запись отсутствует.</returns>
    public override Task<bool> UpdateAsync(
        int id,
        Specialization specialization,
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

            existing.Name = specialization.Name;

            return Task.FromResult(true);
        }
    }

    /// <summary>
    /// Удалить специализацию.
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

            if (store.Trainers.Any(
                trainer => trainer.Specialization.Id == id))
            {
                throw new InvalidOperationException(
                    "Нельзя удалить специализацию, которая назначена тренерам.");
            }

            return Task.FromResult(Items.Remove(existing));
        }
    }
}
