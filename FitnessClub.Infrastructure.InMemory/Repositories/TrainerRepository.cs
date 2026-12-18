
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
    /// <inheritdoc />
    public override Task<IReadOnlyList<TResult>> QueryAsync<TResult>(
        Func<IQueryable<Trainer>, IQueryable<TResult>> query,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (SyncRoot)
        {
            var sessions = store.TrainingSessions.ToLookup(session => session.Trainer.Id);
            var trainers = new List<Trainer>(Items.Count);
            foreach (var trainer in Items)
            {
                var copy = new Trainer
                {
                    Id = trainer.Id,
                    FullName = trainer.FullName,
                    PassportNumber = trainer.PassportNumber,
                    BirthDate = trainer.BirthDate,
                    Gender = trainer.Gender,
                    Specialization = trainer.Specialization,
                    WorkExperience = trainer.WorkExperience
                };
                foreach (var session in sessions[trainer.Id])
                {
                    copy.TrainingSessions.Add(session);
                }

                trainers.Add(copy);
            }

            return Task.FromResult<IReadOnlyList<TResult>>(query(trainers.AsQueryable()).ToList());
        }
    }

    /// <summary>
    /// Обновить информацию о тренере.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="trainer">Новые данные сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true если запись обновлена, false если запись отсутствует.</returns>
    public override Task<bool> UpdateAsync(int id, Trainer trainer, CancellationToken cancellationToken = default)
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

            return Task.FromResult(true);
        }
    }

    /// <summary>
    /// Удалить тренера, если у него нет записей на занятия.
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
                session => session.Trainer.Id == id))
            {
                throw new InvalidOperationException(
                    "Нельзя удалить тренера, у которого есть записи на занятия.");
            }

            return Task.FromResult(Items.Remove(existing));
        }
    }
}
