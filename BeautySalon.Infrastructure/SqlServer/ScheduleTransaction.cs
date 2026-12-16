using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon.Infrastructure.SqlServer;

internal static class ScheduleTransaction
{
    internal static async Task<TResult> SaveScheduleChangeAsync<TResult>(
        this SalonDbContext context, Func<Task<TResult>> change, CancellationToken cancellationToken)
    {
        const int maxAttempts = 3;

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await using var transaction = await context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable, cancellationToken);

                var result = await change();
                await transaction.CommitAsync(cancellationToken);
                return result;
            }
            catch (Exception exception) when (attempt < maxAttempts && IsDeadlock(exception))
            {
                // SQL Server откатил транзакцию — повторяем проверку и сохранение
                context.ChangeTracker.Clear();
                await Task.Delay(TimeSpan.FromMilliseconds(50 * attempt), cancellationToken);
            }
        }
    }

    private static bool IsDeadlock(Exception exception)
    {
        return exception is SqlException { Number: 1205 }
            or DbUpdateException { InnerException: SqlException { Number: 1205 } };
    }
}
