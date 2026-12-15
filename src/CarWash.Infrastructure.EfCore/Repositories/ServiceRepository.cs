using CarWash.Domain.Entities;
using CarWash.Domain.Interfaces;
using CarWash.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace CarWash.Infrastructure.EfCore.Repositories;

/// <summary>
/// Репозиторий услуг в базе данных
/// </summary>
/// <param name="context">Контекст базы данных</param>
public class ServiceRepository(CarWashDbContext context) : EfRepository<Service>(context), IServiceRepository
{
    /// <inheritdoc />
    public async Task<Service?> FindByNameAndCategoryAsync(string name, CarCategory category)
        => await Entities.FirstOrDefaultAsync(s => s.Name == name && s.Category == category);
}
