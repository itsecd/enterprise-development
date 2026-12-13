namespace AutoService.Domain;

/// <summary>Репозиторий автомобилей.</summary>
public interface ICarRepository : IRepository<Car>
{
    /// <summary>Возвращает автомобили указанного клиента.</summary>
    public Task<IReadOnlyList<Car>> ListByClientAsync(int clientId, CancellationToken cancellationToken);
}
