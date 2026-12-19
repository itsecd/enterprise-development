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
public class DishService(
    IRepository<Dish> dishes,
    IRepository<Restaurant> restaurants,
    IRepository<DishCategory> categories,
    IRepository<OrderItem> orderItems) : IDishService
{
    /// <summary>
    /// Возвращает список блюд.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<IReadOnlyList<DishDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return (await dishes.GetAllAsync(cancellationToken)).Select(ToDto).ToArray();
    }

    /// <summary>
    /// Возвращает блюдо по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<DishDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await dishes.GetByIdAsync(id, cancellationToken);
        if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
        return ToDto(entity);
    }

    /// <summary>
    /// Создаёт блюдо по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания блюда.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<DishDto> CreateAsync(DishCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        await ValidateAsync(dto, cancellationToken);
        var entity = ToEntity(dto);
        var created = await dishes.AddAsync(entity, cancellationToken);
        return ToDto(created);
    }

    /// <summary>
    /// Изменяет блюдо с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    /// <param name="dto">Новые данные блюда.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task UpdateAsync(int id, DishCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        if (!await dishes.AnyAsync(entity => entity.Id == id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
        await ValidateAsync(dto, cancellationToken);
        if (!await dishes.UpdateAsync(id, ToEntity(dto), cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
    }

    /// <summary>
    /// Удаляет блюдо с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        if (!await dishes.AnyAsync(entity => entity.Id == id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");

        if (await orderItems.AnyAsync(item => item.DishId == id, cancellationToken))
            throw new EntityConflictException("На сущность есть ссылки.");

        if (!await dishes.DeleteAsync(id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
    }

    private async Task ValidateAsync(DishCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Обязательные текстовые поля должны быть заполнены.");

        if (!await categories.AnyAsync(entity => entity.Id == dto.CategoryId, cancellationToken)
            || !await restaurants.AnyAsync(entity => entity.Id == dto.RestaurantId, cancellationToken))
            throw new ArgumentException("Связанная сущность не найдена.");
    }

    private static DishDto ToDto(Dish entity) => new(entity.Id, entity.Name, entity.Weight, entity.Price, entity.CategoryId, entity.RestaurantId);

    private static Dish ToEntity(DishCreateUpdateDto dto) => new() { Name = dto.Name, Weight = dto.Weight, Price = dto.Price, CategoryId = dto.CategoryId, RestaurantId = dto.RestaurantId };
}
