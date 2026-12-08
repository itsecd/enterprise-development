using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>
/// Работа с ресторанами.
/// </summary>
/// <param name="restaurants">Репозиторий ресторанов.</param>
/// <param name="dishes">Репозиторий блюд.</param>
/// <param name="orders">Репозиторий заказов.</param>
/// <param name="dataLock">Общая блокировка для операций с данными.</param>
public class RestaurantService(
    IRepository<Restaurant> restaurants,
    IRepository<Dish> dishes,
    IRepository<Order> orders,
    Lock dataLock)
{
    /// <summary>
    /// Возвращает список ресторанов.
    /// </summary>
    public IReadOnlyList<RestaurantDto> GetAll()
    {
        lock (dataLock)
        {
            return restaurants.GetAll().Select(ToDto).ToArray();
        }
    }

    /// <summary>
    /// Возвращает ресторан по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    public RestaurantDto GetById(int id)
    {
        lock (dataLock)
        {
            var entity = restaurants.GetById(id);
            if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
            return ToDto(entity);
        }
    }

    /// <summary>
    /// Создаёт ресторан по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания ресторана.</param>
    public RestaurantDto Create(RestaurantDto dto)
    {
        lock (dataLock)
        {
            Validate(dto);
            var entity = ToEntity(dto);
            restaurants.Add(entity);
            return ToDto(entity);
        }
    }

    /// <summary>
    /// Изменяет ресторан с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    /// <param name="dto">Новые данные ресторана.</param>
    public void Update(int id, RestaurantDto dto)
    {
        lock (dataLock)
        {
            if (restaurants.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");
            Validate(dto);
            restaurants.Update(id, ToEntity(dto));
        }
    }

    /// <summary>
    /// Удаляет ресторан с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    public void Delete(int id)
    {
        lock (dataLock)
        {
            if (restaurants.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");

            if (orders.GetAll().Any(order => order.RestaurantId == id) || dishes.GetAll().Any(dish => dish.RestaurantId == id))
                throw new EntityConflictException("На сущность есть ссылки.");

            restaurants.Delete(id);
        }
    }

    private void Validate(RestaurantDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Address))
            throw new ArgumentException("Обязательные текстовые поля должны быть заполнены.");

    }

    private static RestaurantDto ToDto(Restaurant entity) => new(entity.Id, entity.Name, entity.Address, entity.Rating, entity.OpeningTime, entity.ClosingTime);

    private static Restaurant ToEntity(RestaurantDto dto) => new() { Name = dto.Name, Address = dto.Address, Rating = dto.Rating, OpeningTime = dto.OpeningTime, ClosingTime = dto.ClosingTime };
}
