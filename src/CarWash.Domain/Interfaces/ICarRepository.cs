using CarWash.Domain.Entities;

namespace CarWash.Domain.Interfaces;

/// <summary>
/// Репозиторий автомобилей
/// </summary>
public interface ICarRepository : IRepository<Car>
{
    /// <summary>
    /// Ищет автомобиль по госномеру
    /// </summary>
    /// <param name="licensePlate">Государственный регистрационный номер</param>
    /// <returns>Автомобиль или null, если не найден</returns>
    public Task<Car?> FindByLicensePlateAsync(string licensePlate);
}
