namespace AutoService.Domain;

/// <summary>Граница атомарного сохранения изменений репозиториев.</summary>
public interface IUnitOfWork
{
    /// <summary>Сохраняет изменения текущей операции.</summary>
    public Task SaveChangesAsync(CancellationToken cancellationToken);
}
