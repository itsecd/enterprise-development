using FoodDelivery.Application.Abstractions;
using FoodDelivery.Application.Contracts.Restaurants;
using FoodDelivery.Domain;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Прикладной сервис управления ресторанами.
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
    public RestaurantDto Create(RestaurantCreateUpdateDto dto)
    {
        var entity = mapper.Map<Restaurant>(dto);
        entity.Id = restaurantRepository.GenerateNextId();

        var created = restaurantRepository.Add(entity);
        return mapper.Map<RestaurantDto>(created);
    }

    /// <inheritdoc />
    public RestaurantDto Get(int id)
    {
        var entity = restaurantRepository.GetById(id)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {id} не найден.");

        return mapper.Map<RestaurantDto>(entity);
    }

    /// <inheritdoc />
    public IReadOnlyList<RestaurantDto> GetAll()
    {
        var entities = restaurantRepository.GetAll();
        return mapper.Map<List<RestaurantDto>>(entities);
    }

    /// <inheritdoc />
    public RestaurantDto Update(int id, RestaurantCreateUpdateDto dto)
    {
        var existing = restaurantRepository.GetById(id)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {id} не найден.");

        mapper.Map(dto, existing);
        existing.Id = id;

        var updated = restaurantRepository.Update(id, existing)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {id} не найден.");

        return mapper.Map<RestaurantDto>(updated);
    }

    /// <inheritdoc />
    public void Delete(int id)
    {
        if (restaurantRepository.GetById(id) is null)
        {
            throw new KeyNotFoundException($"Ресторан с идентификатором {id} не найден.");
        }

        if (orderRepository.GetAll().Any(order => order.RestaurantId == id))
        {
            throw new InvalidOperationException(
                $"Невозможно удалить ресторан с идентификатором {id}, так как на него ссылаются существующие заказы.");
        }

        restaurantRepository.Delete(id);
    }
}
