using System.Linq.Expressions;
using FitnessClub.Application.Exceptions;
using FitnessClub.Domain.Entities;
using FitnessClub.Domain.Interfaces;
using FitnessClub.Infrastructure.EfCore.Persistence;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace FitnessClub.Infrastructure.EfCore.Repositories;

/// <summary>
/// Реализует базовые операции репозитория средствами Entity Framework Core
/// </summary>
/// <typeparam name="TEntity">Тип сущности</typeparam>
/// <param name="dbContext">Контекст базы данных</param>
public class EfCoreRepository<TEntity>(
    FitnessClubDbContext dbContext) : IRepository<TEntity>
    where TEntity : Entity
{
    /// <summary>
    /// Контекст текущего scope
    /// </summary>
    protected FitnessClubDbContext DbContext => dbContext;

    /// <summary>
    /// Набор сущностей текущего типа
    /// </summary>
    protected DbSet<TEntity> Entities => dbContext.Set<TEntity>();

    /// <inheritdoc />
    public async Task<IReadOnlyList<TEntity>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await Entities
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<TEntity?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await Entities.SingleOrDefaultAsync(
            entity => entity.Id == id,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<TEntity> AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        Entities.Add(entity);
        await SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc />
    public async Task<TEntity?> UpdateAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        Entities.Update(entity);
        await SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity is null)
            return false;

        Entities.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
    /// <inheritdoc/>
    public Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate, 
        CancellationToken cancellationToken = default)
        => Entities.AnyAsync(predicate, cancellationToken);

    /// <summary>
    /// Сохраняет изменения и преобразует нарушение уникального индекса MySQL в конфликт приложения
    /// </summary>
    private async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is MySqlException { Number: 1062 })
        {
            throw new ConflictException("Ресурс с такими данными уже существует.", exception);
        }
    }
}
