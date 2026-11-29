using TransportCompany.Domain;
using TransportCompany.Domain.Data;
using TransportCompany.Domain.Models;

namespace TransportCompany.Infrastructure.Storage;

/// <summary>
/// Хранилище данных транспортной компании в оперативной памяти
/// </summary>
public class InMemoryStorage
{
    /// <summary>
    /// Справочник моделей транспортных средств
    /// </summary>
    public List<VehicleModel> VehicleModels { get; }

    /// <summary>
    /// Список водителей
    /// </summary>
    public List<Driver> Drivers { get; }

    /// <summary>
    /// Список клиентов
    /// </summary>
    public List<Client> Clients { get; }

    /// <summary>
    /// Парк транспортных средств
    /// </summary>
    public List<Vehicle> Vehicles { get; }

    /// <summary>
    /// Список рейсов
    /// </summary>
    public List<Trip> Trips { get; }

    /// <summary>
    /// Инициализирует хранилище начальными тестовыми данными
    /// </summary>
    public InMemoryStorage()
    {
        var seed = new TransportTestData();

        VehicleModels = [.. seed.VehicleModels];
        Drivers = [.. seed.Drivers];
        Clients = [.. seed.Clients];
        Vehicles = [.. seed.Vehicles];
        Trips = [.. seed.Trips];
    }

    /// <summary>
    /// Возвращает список сущностей указанного типа
    /// </summary>
    public List<TEntity> Set<TEntity>() where TEntity : class, IEntity =>
        typeof(TEntity) switch
        {
            var type when type == typeof(VehicleModel) => VehicleModels as List<TEntity>,
            var type when type == typeof(Driver) => Drivers as List<TEntity>,
            var type when type == typeof(Client) => Clients as List<TEntity>,
            var type when type == typeof(Vehicle) => Vehicles as List<TEntity>,
            var type when type == typeof(Trip) => Trips as List<TEntity>,
            _ => null
        } ?? throw new InvalidOperationException($"Сущность типа {typeof(TEntity).Name} не поддерживается хранилищем.");
}