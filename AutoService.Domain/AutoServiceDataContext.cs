namespace AutoService.Domain;

/// <summary>Хранилище данных автосервиса в памяти.</summary>
public class AutoServiceDataContext
{
    /// <summary>Автомобили, зарегистрированные в автосервисе.</summary>
    public IReadOnlyList<Car> Cars { get; init; } = [];

    /// <summary>Каталог видов работ.</summary>
    public IReadOnlyList<WorkType> WorkTypes { get; init; } = [];

    /// <summary>Клиенты автосервиса.</summary>
    public IReadOnlyList<Client> Clients { get; init; } = [];

    /// <summary>Механики автосервиса.</summary>
    public IReadOnlyList<Mechanic> Mechanics { get; init; } = [];

    /// <summary>Заказы на обслуживание.</summary>
    public IReadOnlyList<Order> Orders { get; init; } = [];
}
