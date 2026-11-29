using FoodDelivery.Application.Contracts.Dishes;
using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Сервис управления блюдами.
/// </summary>
/// <param name="dishRepository">Репозиторий блюд.</param>
/// <param name="categoryRepository">Репозиторий категорий.</param>
/// <param name="restaurantRepository">Репозиторий ресторанов.</param>
/// <param name="mapper">Маппер сущностей и DTO.</param>
public sealed class DishService(
    IDishRepository dishRepository,
    ICategoryRepository categoryRepository,
    IRestaurantRepository restaurantRepository,
    IMapper mapper) : IDishService
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<DishDto>> GetAll(CancellationToken ct = default)
    {
        var dishes = await dishRepository.GetAllAsync(ct);
        return dishes.Select(mapper.Map<DishDto>).ToList();
    }

    /// <inheritdoc/>
    public async Task<DishDto> Get(int id, CancellationToken ct = default)
    {
        var dish = await dishRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Dish with Id {id} not found");

        return mapper.Map<DishDto>(dish);
    }

    /// <inheritdoc/>
    public async Task<DishDto> Create(DishCreateUpdateDto dto, CancellationToken ct = default)
    {
        var category = await categoryRepository.GetByIdAsync(dto.CategoryId, ct)
            ?? throw new KeyNotFoundException($"Category with Id {dto.CategoryId} not found");

        var restaurant = await restaurantRepository.GetByIdAsync(dto.RestaurantId, ct)
            ?? throw new KeyNotFoundException($"Restaurant with Id {dto.RestaurantId} not found");

        var dish = mapper.Map<Dish>(dto);
        dish.Category = category;
        dish.Restaurant = restaurant;

        await dishRepository.AddAsync(dish, ct);
        return mapper.Map<DishDto>(dish);
    }

    /// <inheritdoc/>
    public async Task<DishDto> Update(int id, DishCreateUpdateDto dto, CancellationToken ct = default)
    {
        var dish = await dishRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Dish with Id {id} not found");

        var category = await categoryRepository.GetByIdAsync(dto.CategoryId, ct)
            ?? throw new KeyNotFoundException($"Category with Id {dto.CategoryId} not found");

        var restaurant = await restaurantRepository.GetByIdAsync(dto.RestaurantId, ct)
            ?? throw new KeyNotFoundException($"Restaurant with Id {dto.RestaurantId} not found");

        if (dish.Restaurant.Id != restaurant.Id && await dishRepository.IsUsedInOrdersAsync(id, ct))
        {
            throw new InvalidOperationException($"Dish with Id {id} is referenced by existing orders and cannot change restaurant.");
        }

        mapper.Map(dto, dish);
        dish.Category = category;
        dish.Restaurant = restaurant;

        await dishRepository.SaveChangesAsync(ct);
        return mapper.Map<DishDto>(dish);
    }

    /// <inheritdoc/>
    public async Task Delete(int id, CancellationToken ct = default)
    {
        var dish = await dishRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Dish with Id {id} not found");

        if (await dishRepository.IsUsedInOrdersAsync(id, ct))
        {
            throw new InvalidOperationException($"Dish with Id {id} is referenced by existing orders and cannot be deleted.");
        }

        await dishRepository.RemoveAsync(dish, ct);
    }
}
