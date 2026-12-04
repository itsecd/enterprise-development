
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
    /// <returns>true если запись обновлена, false если запись отсутствует.</returns>
    public override bool Update(int id, Specialization specialization)
    {
        lock (SyncRoot)
        {
            var existing = Items.FirstOrDefault(
                item => item.Id == id);

            if (existing is null)
            {
                return false;
            }

            existing.Name = specialization.Name;

            return true;
        }
    }

    /// <summary>
    /// Удалить специализацию.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    /// <returns>true если запись удалена, false если запись отсутствует.</returns>
    public override bool Delete(int id)
    {
        lock (SyncRoot)
        {
            var existing = Items.FirstOrDefault(
                item => item.Id == id);

            if (existing is null)
            {
                return false;
            }

            if (store.Trainers.Any(
                trainer => trainer.Specialization.Id == id))
            {
                throw new InvalidOperationException(
                    "Нельзя удалить специализацию, которая назначена тренерам.");
            }

            return Items.Remove(existing);
        }
    }
}
