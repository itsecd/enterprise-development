using CarWash.Domain.Entities;
using CarWash.Shared.Enums;

namespace CarWash.Domain.Interfaces;

/// <summary>
/// Репозиторий услуг
/// </summary>
public interface IServiceRepository : IRepository<Service>
{
    /// <summary>
    /// Ищет услугу по названию и категории автомобиля
    /// </summary>
    /// <param name="name">Название услуги</param>
    /// <param name="category">Категория автомобиля</param>
    /// <returns>Услуга или null, если не найдена</returns>
    public Task<Service?> FindByNameAndCategoryAsync(string name, CarCategory category);
}
