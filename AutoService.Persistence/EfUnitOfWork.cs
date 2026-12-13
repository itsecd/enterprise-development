using AutoService.Domain;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Persistence;

internal sealed class EfUnitOfWork(AutoServiceDbContext db) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new RepositoryConflictException("The record was changed or deleted by another request.", exception);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new RepositoryConflictException("A record with the same unique value already exists.", exception);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 547 })
        {
            throw new RepositoryConflictException("The change conflicts with a related record or a data constraint.", exception);
        }
    }
}
