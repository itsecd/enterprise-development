using FoodDelivery.Application.Contracts.Restaurants;
using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Сервис управления ресторанами.
/// </summary>
/// <param name="restaurantRepository">Репозиторий ресторанов.</param>
/// <param name="mapper">Маппер сущностей и DTO.</param>
public sealed class RestaurantService(IRestaurantRepository restaurantRepository, IMapper mapper) : IRestaurantService
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<RestaurantDto>> GetAll(CancellationToken ct = default)
    {
        var restaurants = await restaurantRepository.GetAllAsync(ct);
        return restaurants.Select(mapper.Map<RestaurantDto>).ToList();
    }

    /// <inheritdoc/>
    public async Task<RestaurantDto> Get(int id, CancellationToken ct = default)
    {
        var restaurant = await restaurantRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Restaurant with Id {id} not found");

        return mapper.Map<RestaurantDto>(restaurant);
    }

    /// <inheritdoc/>
    public async Task<RestaurantDto> Create(RestaurantCreateUpdateDto dto, CancellationToken ct = default)
    {
        ValidateWorkingHours(dto);

        var restaurant = mapper.Map<Restaurant>(dto);
        await restaurantRepository.AddAsync(restaurant, ct);
        return mapper.Map<RestaurantDto>(restaurant);
    }

    /// <inheritdoc/>
    public async Task<RestaurantDto> Update(int id, RestaurantCreateUpdateDto dto, CancellationToken ct = default)
    {
        ValidateWorkingHours(dto);

        var restaurant = await restaurantRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Restaurant with Id {id} not found");

        mapper.Map(dto, restaurant);
        await restaurantRepository.SaveChangesAsync(ct);
        return mapper.Map<RestaurantDto>(restaurant);
    }

    /// <inheritdoc/>
    public async Task Delete(int id, CancellationToken ct = default)
    {
        var restaurant = await restaurantRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Restaurant with Id {id} not found");

        if (await restaurantRepository.HasDishesOrOrdersAsync(id, ct))
        {
            throw new InvalidOperationException($"Restaurant with Id {id} is referenced by existing dishes or orders and cannot be deleted.");
        }

        await restaurantRepository.RemoveAsync(restaurant, ct);
    }

    private static void ValidateWorkingHours(RestaurantCreateUpdateDto dto)
    {
        if (dto.OpeningTime >= dto.ClosingTime)
        {
            throw new ArgumentException("Restaurant opening time must be earlier than closing time.");
        }
    }
}
