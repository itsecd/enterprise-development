namespace FoodDelivery.Application.Abstractions;

/// <summary>
/// Базовый контракт потокобезопасного репозитория для работы с сущностями.
/// </summary>
/// <typeparam name="TEntity">Тип доменной сущности.</typeparam>
/// <typeparam name="TKey">Тип идентификатора сущности.</typeparam>
public interface IRepository<TEntity, TKey>
    where TEntity : class
    where TKey : struct
{
    /// <summary>
    /// Возвращает все сущности из хранилища.
    /// </summary>
    /// <returns>Коллекция всех сущностей.</returns>
    public IReadOnlyList<TEntity> GetAll();

    /// <summary>
    /// Возвращает сущность по идентификатору или <see langword="null"/>, если сущность не найдена.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <returns>Найденная сущность или <see langword="null"/>.</returns>
    public TEntity? GetById(TKey id);

    /// <summary>
    /// Добавляет новую сущность в хранилище.
    /// </summary>
    /// <param name="entity">Добавляемая сущность.</param>
    /// <returns>Добавленная сущность.</returns>
    public TEntity Add(TEntity entity);

    /// <summary>
    /// Обновляет существующую сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="entity">Обновлённая сущность.</param>
    /// <returns>Обновлённая сущность или <see langword="null"/>, если сущность не найдена.</returns>
    public TEntity? Update(TKey id, TEntity entity);

    /// <summary>
    /// Удаляет сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    /// <returns><see langword="true"/>, если сущность была удалена; иначе <see langword="false"/>.</returns>
    public bool Delete(TKey id);

    /// <summary>
    /// Генерирует следующий уникальный идентификатор сущности.
    /// </summary>
    /// <returns>Сгенерированный идентификатор.</returns>
    public TKey GenerateNextId();
}
