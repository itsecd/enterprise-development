
using FitnessClub.Domain.Entities;

namespace FitnessClub.Infrastructure.InMemory.Repositories;

/// <summary>
/// Репозиторий тренеров фитнес-клуба.
/// </summary>
/// <param name="store">Хранилище текущих данных фитнес-клуба.</param>
public class TrainerRepository(FitnessClubStore store)
    : InMemoryRepository<Trainer>(
        store.Trainers,
        store.SyncRoot,
        trainer => trainer.Id,
        (trainer, id) => trainer.Id = id)
{
    /// <summary>
    /// Обновить информацию о тренере.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="trainer">Новые данные сущности.</param>
    public override bool Update(int id, Trainer trainer)
    {
        lock (SyncRoot)
        {
            var existing = Items.FirstOrDefault(
                item => item.Id == id);

            if (existing is null)
            {
                return false;
            }

            var specialization = store.Specializations
                .FirstOrDefault(s => s.Id == trainer.Specialization.Id);

            if (specialization is null)
            {
                throw new ArgumentException(
                    "Указанная специализация не найдена.");
            }

            existing.PassportNumber = trainer.PassportNumber;
            existing.FullName = trainer.FullName;
            existing.Gender = trainer.Gender;
            existing.BirthDate = trainer.BirthDate;
            existing.Specialization = specialization;
            existing.WorkExperience = trainer.WorkExperience;

            return true;
        }
    }

    /// <summary>
    /// Удалить тренера, если у него нет записей на занятия.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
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
                session => session.Trainer.Id == id))
            {
                throw new InvalidOperationException(
                    "Нельзя удалить тренера, у которого есть записи на занятия.");
            }

            return Items.Remove(existing);
        }
    }
}
