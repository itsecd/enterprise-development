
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
    /// <returns>true если запись обновлена, false если запись отсутствует.</returns>
    public override bool Update(int id, Gym gym)
    {
        lock (SyncRoot)
        {
            var existing = Items.FirstOrDefault(
                item => item.Id == id);

            if (existing is null)
            {
                return false;
            }

            existing.Name = gym.Name;

            return true;
        }
    }

    /// <summary>
    /// Удалить зал, если в нём нет записей на занятия.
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

            if (store.TrainingSessions.Any(
                session => session.Gym.Id == id))
            {
                throw new InvalidOperationException(
                    "Нельзя удалить зал, в котором есть записи на занятия.");
            }

            return Items.Remove(existing);
        }
    }
}
