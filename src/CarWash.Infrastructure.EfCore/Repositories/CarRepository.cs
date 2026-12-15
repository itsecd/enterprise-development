using CarWash.Domain.Entities;
using CarWash.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarWash.Infrastructure.EfCore.Repositories;

/// <summary>
/// Репозиторий автомобилей в базе данных
/// </summary>
/// <param name="context">Контекст базы данных</param>
public class CarRepository(CarWashDbContext context) : EfRepository<Car>(context), ICarRepository
{
    /// <inheritdoc />
    public async Task<Car?> FindByLicensePlateAsync(string licensePlate)
        => await Entities.FirstOrDefaultAsync(c => c.LicensePlate == licensePlate);
}
