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
    public IQueryable<T> Query() => context.Set<T>().AsNoTracking();

    /// <inheritdoc />
    public T? GetById(int id) => context.Set<T>().Find(id);

    /// <inheritdoc />
    public T Add(T entity)
    {
        context.Add(entity);
        context.SaveChanges();
        return entity;
    }

    /// <inheritdoc />
    public bool Update(int id, T entity)
    {
        var entry = context.Entry(entity);
        entry.Property("Id").CurrentValue = id;
        entry.State = EntityState.Modified;

        try
        {
            context.SaveChanges();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }

    /// <inheritdoc />
    public bool Delete(int id) =>
        context.Set<T>().Where(item => EF.Property<int>(item, "Id") == id).ExecuteDelete() > 0;
}
