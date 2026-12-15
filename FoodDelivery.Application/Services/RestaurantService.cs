using Microsoft.Extensions.Logging;
using FoodDelivery.Contracts.Restaurants;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Repositories;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Сервис для управления ресторанами-партнёрами.
/// </summary>
public class RestaurantService(IRepository<Restaurant> repository, ILogger<RestaurantService> logger) : IRestaurantService
{
    public async Task<IReadOnlyList<RestaurantDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var restaurants = await repository.GetAllAsync(cancellationToken);
        return [.. restaurants.Select(r => new RestaurantDto(r.Id, r.Name, r.Address, r.Rating, r.OpenTime, r.CloseTime))];
    }

    public async Task<RestaurantDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var r = await repository.GetByIdAsync(id, cancellationToken);
        return r is null ? null : new RestaurantDto(r.Id, r.Name, r.Address, r.Rating, r.OpenTime, r.CloseTime);
    }

    public async Task<RestaurantDto> CreateAsync(RestaurantCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new Restaurant
        {
            Name = dto.Name,
            Address = dto.Address,
            Rating = dto.Rating,
            OpenTime = dto.OpenTime,
            CloseTime = dto.CloseTime
        };
        var created = await repository.CreateAsync(entity, cancellationToken);
        logger.LogInformation("Создан ресторан с Id = {Id}", created.Id);
        return new RestaurantDto(created.Id, created.Name, created.Address, created.Rating, created.OpenTime, created.CloseTime);
    }

    public async Task<bool> UpdateAsync(int id, RestaurantCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await repository.GetByIdAsync(id, cancellationToken);
        if (existing is null) return false;

        existing.Name = dto.Name;
        existing.Address = dto.Address;
        existing.Rating = dto.Rating;
        existing.OpenTime = dto.OpenTime;
        existing.CloseTime = dto.CloseTime;

        var result = await repository.UpdateAsync(existing, cancellationToken);
        logger.LogInformation("Обновлен ресторан с Id = {Id}", id);
        return result;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await repository.DeleteAsync(id, cancellationToken);
        logger.LogInformation("Удален ресторан с Id = {Id}", id);
    }
}