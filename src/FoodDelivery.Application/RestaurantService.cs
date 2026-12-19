using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>
/// Работа с ресторанами.
/// </summary>
/// <param name="restaurants">Репозиторий ресторанов.</param>
/// <param name="dishes">Репозиторий блюд.</param>
/// <param name="orders">Репозиторий заказов.</param>
public class RestaurantService(
    IRepository<Restaurant> restaurants,
    IRepository<Dish> dishes,
    IRepository<Order> orders) : IRestaurantService
{
    /// <summary>
    /// Возвращает список ресторанов.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<IReadOnlyList<RestaurantDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return (await restaurants.GetAllAsync(cancellationToken)).Select(ToDto).ToArray();
    }

    /// <summary>
    /// Возвращает ресторан по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<RestaurantDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await restaurants.GetByIdAsync(id, cancellationToken);
        if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
        return ToDto(entity);
    }

    /// <summary>
    /// Создаёт ресторан по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания ресторана.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<RestaurantDto> CreateAsync(RestaurantCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        Validate(dto);
        var entity = ToEntity(dto);
        var created = await restaurants.AddAsync(entity, cancellationToken);
        return ToDto(created);
    }

    /// <summary>
    /// Изменяет ресторан с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    /// <param name="dto">Новые данные ресторана.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task UpdateAsync(int id, RestaurantCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        if (!await restaurants.AnyAsync(entity => entity.Id == id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
        Validate(dto);
        if (!await restaurants.UpdateAsync(id, ToEntity(dto), cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
    }

    /// <summary>
    /// Удаляет ресторан с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        if (!await restaurants.AnyAsync(entity => entity.Id == id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");

        if (await orders.AnyAsync(order => order.RestaurantId == id, cancellationToken)
            || await dishes.AnyAsync(dish => dish.RestaurantId == id, cancellationToken))
            throw new EntityConflictException("На сущность есть ссылки.");

        if (!await restaurants.DeleteAsync(id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
    }

    private static void Validate(RestaurantCreateUpdateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Address))
            throw new ArgumentException("Обязательные текстовые поля должны быть заполнены.");
    }

    private static RestaurantDto ToDto(Restaurant entity) => new(entity.Id, entity.Name, entity.Address, entity.Rating, entity.OpeningTime, entity.ClosingTime);

    private static Restaurant ToEntity(RestaurantCreateUpdateDto dto) => new() { Name = dto.Name, Address = dto.Address, Rating = dto.Rating, OpeningTime = dto.OpeningTime, ClosingTime = dto.ClosingTime };
}
