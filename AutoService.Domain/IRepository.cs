namespace AutoService.Domain;

/// <summary>Операции загрузки и изменения сущностей в рамках единицы работы.</summary>
/// <typeparam name="TEntity">Тип сущности.</typeparam>
public interface IRepository<TEntity> where TEntity : class
{
    /// <summary>Возвращает записи в порядке идентификатора.</summary>
    public Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken);

    /// <summary>Загружает запись для чтения или изменения в текущей единице работы.</summary>
    public Task<TEntity?> FindAsync(int id, CancellationToken cancellationToken);

    /// <summary>Добавляет запись в текущую единицу работы.</summary>
    public void Add(TEntity entity);

    /// <summary>Отмечает запись для удаления.</summary>
    public void Remove(TEntity entity);
}
