
using FitnessClub.Domain.Entities;

namespace FitnessClub.Infrastructure.InMemory.Repositories;

/// <summary>
/// Репозиторий клиентов с хранением данных в памяти.
/// </summary>
/// <param name="store">Хранилище текущих данных фитнес-клуба.</param>
public class ClientRepository(FitnessClubStore store)
    : InMemoryRepository<Client>(
        store.Clients,
        store.SyncRoot,
        client => client.Id,
        (client, id) => client.Id = id)
{
    /// <summary>
    /// Обновить информацию о клиенте.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="client">Новые данные сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true если запись обновлена, false если запись отсутствует.</returns>
    public override Task<bool> UpdateAsync(int id, Client client, CancellationToken cancellationToken = default)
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

            existing.PassportNumber = client.PassportNumber;
            existing.FullName = client.FullName;
            existing.Gender = client.Gender;
            existing.BirthDate = client.BirthDate;
            existing.PhoneNumber = client.PhoneNumber;
            existing.SubscriptionStartDate = client.SubscriptionStartDate;
            existing.SubscriptionEndDate = client.SubscriptionEndDate;

            return Task.FromResult(true);
        }
    }

    /// <summary>
    /// Удалить клиента, если у него нет записей на занятия.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true если запись удалена, false если запись отсутствует.</returns>
    public override Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (SyncRoot)
        {
            var client = Items.FirstOrDefault(
                item => item.Id == id);

            if (client is null)
            {
                return Task.FromResult(false);
            }

            if (store.TrainingSessions.Any(
                session => session.Client.Id == id))
            {
                throw new InvalidOperationException(
                    "Нельзя удалить клиента, у которого есть записи на занятия.");
            }

            return Task.FromResult(Items.Remove(client));
        }
    }
}
