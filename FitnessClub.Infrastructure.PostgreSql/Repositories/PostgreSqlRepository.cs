using System.Linq.Expressions;
using FitnessClub.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Infrastructure.PostgreSql.Repositories;

/// <summary>
/// Репозиторий для чтения и изменения сущностей фитнес-клуба.
/// </summary>
/// <typeparam name="T">Тип сохраняемой сущности.</typeparam>
/// <param name="context">Контекст базы данных фитнес-клуба.</param>
public class PostgreSqlRepository<T>(FitnessClubContext context) : IRepository<T> where T : class
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<TResult>> QueryAsync<TResult>(
        Func<IQueryable<T>, IQueryable<TResult>> query,
        CancellationToken cancellationToken = default) =>
        await query(context.Set<T>().AsNoTracking()).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default) =>
        context.Set<T>().AnyAsync(predicate, cancellationToken);

    /// <inheritdoc />
    public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Set<T>().FindAsync([id], cancellationToken);

    /// <inheritdoc />
    public Task<TResult?> GetByIdAsync<TResult>(
        int id,
        Expression<Func<T, TResult>> selector,
        CancellationToken cancellationToken = default) where TResult : class =>
        context.Set<T>().AsNoTracking()
            .Where(item => EF.Property<int>(item, "Id") == id)
            .Select(selector)
            .SingleOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await context.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(int id, T entity, CancellationToken cancellationToken = default)
    {
        var entry = context.Entry(entity);
        entry.Property("Id").CurrentValue = id;
        entry.State = EntityState.Modified;

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Set<T>()
            .Where(item => EF.Property<int>(item, "Id") == id)
            .ExecuteDeleteAsync(cancellationToken) > 0;
}
