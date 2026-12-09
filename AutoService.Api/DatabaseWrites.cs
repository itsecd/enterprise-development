using AutoService.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Api;

internal static class DatabaseWrites
{
    public static async Task<IResult> SaveAsync(
        AutoServiceDbContext db, Func<IResult> success, CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);

            return success();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Results.Conflict(new { message = "The record was changed or deleted by another request." });
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Results.Conflict(new { message = "A record with the same unique value already exists." });
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 547 })
        {
            return Results.Conflict(new { message = "The change conflicts with a related record or a data constraint." });
        }
    }

    public static IResult Invalid(string field, string message)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]> { [field] = [message] });
    }
}
