using AutoService.Domain;

namespace AutoService.Application;

internal abstract class CrudService<TEntity, TCreate, TUpdate, TResponse>(
    IRepository<TEntity> repository, IUnitOfWork unitOfWork) : ICrudService<TCreate, TUpdate, TResponse>
    where TEntity : class
    where TCreate : class
    where TUpdate : class
{
    public async Task<IReadOnlyList<TResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);

        return [.. entities.Select(ToResponse)];
    }

    public async Task<TResponse> GetAsync(int id, CancellationToken cancellationToken)
    {
        return ToResponse(await FindRequiredAsync(id, cancellationToken));
    }

    public async Task<TResponse> CreateAsync(TCreate input, CancellationToken cancellationToken)
    {
        InputValidation.Validate(input);
        var entity = await CreateEntityAsync(input, cancellationToken);

        repository.Add(entity);
        await SaveAsync(cancellationToken);

        return ToResponse(entity);
    }

    public async Task UpdateAsync(int id, TUpdate input, CancellationToken cancellationToken)
    {
        InputValidation.Validate(input);
        var entity = await FindRequiredAsync(id, cancellationToken);

        await UpdateEntityAsync(entity, input, cancellationToken);
        await SaveAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await FindRequiredAsync(id, cancellationToken);

        repository.Remove(entity);
        await SaveAsync(cancellationToken);
    }

    protected abstract TResponse ToResponse(TEntity entity);

    protected abstract ValueTask<TEntity> CreateEntityAsync(TCreate input, CancellationToken cancellationToken);

    protected abstract ValueTask UpdateEntityAsync(TEntity entity, TUpdate input, CancellationToken cancellationToken);

    protected async Task<TEntity> FindRequiredAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.FindAsync(id, cancellationToken) ?? throw new ResourceNotFoundException(typeof(TEntity).Name, id);
    }

    protected async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (RepositoryConflictException exception)
        {
            throw new ResourceConflictException(exception.Message, exception);
        }
    }
}
