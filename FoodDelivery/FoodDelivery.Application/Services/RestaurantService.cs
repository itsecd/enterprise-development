using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Contracts.Interfaces;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Управляет ресторанами в системе доставки
/// </summary>
/// <param name="repository">Репозиторий для работы с ресторанами</param>
public sealed class RestaurantService(IRestaurantRepository repository) : IRestaurantService
{
    /// <summary>
    /// Возвращает все рестораны из хранилища
    /// </summary>
    /// <returns>Список ресторанов</returns>
    public async Task<IReadOnlyList<RestaurantDto>> GetAllAsync() =>
        (await repository.GetAllAsync()).Select(Map).ToList();

    /// <summary>
    /// Возвращает информацию о ресторане по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор ресторана</param>
    /// <returns>Данные ресторана</returns>
    public async Task<RestaurantDto?> GetByIdAsync(int id) =>
        await repository.GetByIdAsync(id) is { } x ? Map(x) : null;

    /// <summary>
    /// Создаёт новый ресторан
    /// </summary>
    /// <param name="dto">Параметры нового ресторана</param>
    /// <returns>Созданный ресторан с идентификатором</returns>
    public async Task<RestaurantDto> CreateAsync(CreateRestaurantDto dto)
    {
        var entity = new Restaurant
        {
            Name = dto.Name,
            Address = dto.Address,
            Rating = dto.Rating,
            WorkingHours = dto.WorkingHours,
            IsActive = dto.IsActive
        };
        await repository.AddAsync(entity);
        return Map(entity);
    }

    /// <summary>
    /// Обновляет сведения о ресторане
    /// </summary>
    /// <param name="id">Идентификатор ресторана</param>
    /// <param name="dto">Новые данные ресторана</param>
    /// <returns>Статус обновления записи</returns>
    public async Task<bool> UpdateAsync(int id, CreateRestaurantDto dto)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return false;
        existing.Name = dto.Name;
        existing.Address = dto.Address;
        existing.Rating = dto.Rating;
        existing.WorkingHours = dto.WorkingHours;
        existing.IsActive = dto.IsActive;
        await repository.UpdateAsync(existing);
        return true;
    }

    /// <summary>
    /// Удаляет ресторан по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор ресторана</param>
    /// <returns>Статус удаления ресторана</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return false;
        await repository.DeleteAsync(id);
        return true;
    }

    /// <summary>
    /// Формирует объект ресторана
    /// </summary>
    private static RestaurantDto Map(Restaurant x) =>
        new(x.Id, x.Name, x.Address, x.Rating, x.WorkingHours, x.IsActive);
}