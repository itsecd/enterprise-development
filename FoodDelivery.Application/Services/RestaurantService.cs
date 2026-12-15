using FoodDelivery.Application.Contracts.Restaurants;
using FoodDelivery.Domain;
using FoodDelivery.Domain.Repositories;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Асинхронный прикладной сервис управления ресторанами.
/// </summary>
/// <param name="restaurantRepository">Репозиторий ресторанов.</param>
/// <param name="orderRepository">Репозиторий заказов для проверки ссылочной целостности.</param>
/// <param name="mapper">Маппер сущностей и DTO.</param>
public class RestaurantService(
    IRepository<Restaurant, int> restaurantRepository,
    IOrderRepository orderRepository,
    IMapper mapper) : IRestaurantService
{
    /// <inheritdoc />
    public async Task<RestaurantDto> CreateAsync(RestaurantCreateUpdateDto dto)
    {
        var entity = mapper.Map<Restaurant>(dto);
        var created = await restaurantRepository.AddAsync(entity);
        return mapper.Map<RestaurantDto>(created);
    }

    /// <inheritdoc />
    public async Task<RestaurantDto> GetAsync(int id)
    {
        var entity = await restaurantRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {id} не найден.");

        return mapper.Map<RestaurantDto>(entity);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RestaurantDto>> GetAllAsync()
    {
        var entities = await restaurantRepository.GetAllAsync();
        return mapper.Map<List<RestaurantDto>>(entities);
    }

    /// <inheritdoc />
    public async Task<RestaurantDto> UpdateAsync(int id, RestaurantCreateUpdateDto dto)
    {
        var existing = await restaurantRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {id} не найден.");

        mapper.Map(dto, existing);
        existing.Id = id;

        var updated = await restaurantRepository.UpdateAsync(id, existing);
        return mapper.Map<RestaurantDto>(updated);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id)
    {
        if (await restaurantRepository.GetByIdAsync(id) is null)
        {
            throw new KeyNotFoundException($"Ресторан с идентификатором {id} не найден.");
        }

        var orders = await orderRepository.GetAllAsync();
        if (orders.Any(order => order.RestaurantId == id))
        {
            throw new InvalidOperationException(
                $"Невозможно удалить ресторан с идентификатором {id}, так как на него ссылаются существующие заказы.");
        }

        await restaurantRepository.DeleteAsync(id);
    }
}
