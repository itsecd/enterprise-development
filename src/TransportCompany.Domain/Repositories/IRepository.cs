using TransportCompany.Domain.Common;

namespace TransportCompany.Domain.Repositories;

/// <summary>
/// Базовый контракт репозитория для управления коллекцией сущностей
/// </summary>
public interface IRepository<TEntity> where TEntity : class, IEntity
{
    /// <summary>
    /// Возвращает все сущности
    /// </summary>
    public IReadOnlyList<TEntity> GetAll();

    /// <summary>
    /// Возвращает сущность по идентификатору
    /// </summary>
    public TEntity? GetById(int id);

    /// <summary>
    /// Добавляет новую сущность и присваивает ей идентификатор
    /// </summary>
    public TEntity Add(TEntity entity);

    /// <summary>
    /// Обновляет существующую сущность
    /// </summary>
    public bool Update(int id, TEntity entity);

    /// <summary>
    /// Удаляет сущность по идентификатору
    /// </summary>
    public bool Delete(int id);
}