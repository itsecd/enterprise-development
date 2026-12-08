using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>
/// Работа с блюдами.
/// </summary>
/// <param name="dishes">Репозиторий блюд.</param>
/// <param name="restaurants">Репозиторий ресторанов.</param>
/// <param name="categories">Репозиторий категорий блюд.</param>
/// <param name="orderItems">Репозиторий позиций заказов.</param>
/// <param name="dataLock">Общая блокировка для операций с данными.</param>
public class DishService(
    IRepository<Dish> dishes,
    IRepository<Restaurant> restaurants,
    IRepository<DishCategory> categories,
    IRepository<OrderItem> orderItems,
    Lock dataLock)
{
    /// <summary>
    /// Возвращает список блюд.
    /// </summary>
    public IReadOnlyList<DishDto> GetAll()
    {
        lock (dataLock)
        {
            return dishes.GetAll().Select(ToDto).ToArray();
        }
    }

    /// <summary>
    /// Возвращает блюдо по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    public DishDto GetById(int id)
    {
        lock (dataLock)
        {
            var entity = dishes.GetById(id);
            if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
            return ToDto(entity);
        }
    }

    /// <summary>
    /// Создаёт блюдо по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания блюда.</param>
    public DishDto Create(DishDto dto)
    {
        lock (dataLock)
        {
            Validate(dto);
            var entity = ToEntity(dto);
            dishes.Add(entity);
            return ToDto(entity);
        }
    }

    /// <summary>
    /// Изменяет блюдо с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    /// <param name="dto">Новые данные блюда.</param>
    public void Update(int id, DishDto dto)
    {
        lock (dataLock)
        {
            if (dishes.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");
            Validate(dto);
            dishes.Update(id, ToEntity(dto));
        }
    }

    /// <summary>
    /// Удаляет блюдо с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    public void Delete(int id)
    {
        lock (dataLock)
        {
            if (dishes.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");

            if (orderItems.GetAll().Any(item => item.DishId == id))
                throw new EntityConflictException("На сущность есть ссылки.");

            dishes.Delete(id);
        }
    }

    private void Validate(DishDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Обязательные текстовые поля должны быть заполнены.");

        if (!(categories.GetById(dto.CategoryId) != null && restaurants.GetById(dto.RestaurantId) != null))
            throw new ArgumentException("Связанная сущность не найдена.");

    }

    private static DishDto ToDto(Dish entity) => new(entity.Id, entity.Name, entity.Weight, entity.Price, entity.CategoryId, entity.RestaurantId);

    private static Dish ToEntity(DishDto dto) => new() { Name = dto.Name, Weight = dto.Weight, Price = dto.Price, CategoryId = dto.CategoryId, RestaurantId = dto.RestaurantId };
}
