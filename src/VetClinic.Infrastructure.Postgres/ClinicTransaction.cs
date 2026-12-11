using System.Data;
using Microsoft.EntityFrameworkCore;
using VetClinic.Domain.Interfaces;

namespace VetClinic.Infrastructure.Postgres;

/// <summary>
/// Транзакция уровня Serializable для импорта контракта и связанных сущностей
/// </summary>
public sealed class ClinicTransaction(VetClinicDbContext db) : IClinicTransaction
{
    public Task<T> ExecuteSerializableAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default)
    {
        // AddNpgsqlDbContext включает retry-стратегию, а она требует,
        // чтобы пользовательская транзакция выполнялась через ExecuteAsync.
        var strategy = db.Database.CreateExecutionStrategy();

        return strategy.ExecuteAsync(async token =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                token);

            try
            {
                var result = await operation(token);
                await transaction.CommitAsync(token);
                return result;
            }
            catch
            {
                await transaction.RollbackAsync(token);
                throw;
            }
        }, cancellationToken);
    }
}
