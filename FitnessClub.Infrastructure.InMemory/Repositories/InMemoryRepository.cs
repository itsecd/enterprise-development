
using FitnessClub.Domain.Interfaces;

namespace FitnessClub.Infrastructure.InMemory.Repositories;

/// <summary>
/// Базовый репозиторий для хранения сущностей в памяти.
/// </summary>
/// <typeparam name="T">Тип сущности репозитория.</typeparam>
/// <param name="items">Рабочая коллекция сущностей.</param>
/// <param name="syncRoot">Объект синхронизации рабочих коллекций.</param>
/// <param name="getId">Функция получения идентификатора сущности.</param>
/// <param name="setId">Действие для установки идентификатора сущности.</param>
public abstract class InMemoryRepository<T>(
    List<T> items,
    object syncRoot,
    Func<T, int> getId,
    Action<T, int> setId) : IRepository<T>
    where T : class
{
    /// <summary>
    /// Рабочая коллекция сущностей репозитория.
    /// </summary>
    protected readonly List<T> Items = items;
    /// <summary>
    /// Объект синхронизации доступа к коллекциям.
    /// </summary>
    protected readonly object SyncRoot = syncRoot;

    private readonly Func<T, int> _getId = getId;
    private readonly Action<T, int> _setId = setId;
    private int _nextId = items.Count == 0
        ? 1
        : items.Max(getId) + 1;

    /// <summary>
    /// Получить все сущности.
    /// </summary>
    /// <returns>Запрос к снимку рабочей коллекции.</returns>
    public virtual IQueryable<T> Query()
    {
        lock (SyncRoot)
        {
            return Items.ToArray().AsQueryable();
        }
    }

    /// <summary>
    /// Получить сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор искомой сущности.</param>
    /// <returns>Найденная сущность или null</returns>
    public T? GetById(int id)
    {
        lock (SyncRoot)
        {
            return Items.FirstOrDefault(
                item => _getId(item) == id);
        }
    }

    /// <summary>
    /// Добавить новую сущность.
    /// </summary>
    /// <param name="entity">Добавляемая сущность.</param>
    /// <returns>Добавленная сущность.</returns>
    public T Add(T entity)
    {
        lock (SyncRoot)
        {
            _setId(entity, _nextId++);
            Items.Add(entity);

            return entity;
        }
    }

    /// <summary>
    /// Обновить существующую сущность.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="entity">Новые данные сущности.</param>
    /// <returns>true если сущность обновлена, иначе false.</returns>
    public abstract bool Update(int id, T entity);

    /// <summary>
    /// Удалить сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    /// <returns>true если сущность удалена, иначе false.</returns>
    public virtual bool Delete(int id)
    {
        lock (SyncRoot)
        {
            var entity = Items.FirstOrDefault(
                item => _getId(item) == id);

            return entity is not null && Items.Remove(entity);
        }
    }
}
