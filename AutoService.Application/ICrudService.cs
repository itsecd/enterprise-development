namespace AutoService.Application;

/// <summary>Операции чтения и изменения данных автосервиса.</summary>
/// <typeparam name="TCreate">Данные новой записи.</typeparam>
/// <typeparam name="TUpdate">Данные обновления.</typeparam>
/// <typeparam name="TResponse">Представление записи.</typeparam>
public interface ICrudService<TCreate, TUpdate, TResponse>
{
    /// <summary>Возвращает список записей.</summary>
    public Task<IReadOnlyList<TResponse>> ListAsync(CancellationToken cancellationToken);

    /// <summary>Возвращает запись по идентификатору.</summary>
    public Task<TResponse> GetAsync(int id, CancellationToken cancellationToken);

    /// <summary>Создаёт запись и возвращает её представление.</summary>
    public Task<TResponse> CreateAsync(TCreate input, CancellationToken cancellationToken);

    /// <summary>Обновляет запись.</summary>
    public Task UpdateAsync(int id, TUpdate input, CancellationToken cancellationToken);

    /// <summary>Удаляет запись.</summary>
    public Task DeleteAsync(int id, CancellationToken cancellationToken);
}
