using FoodDelivery.Application.Abstractions;
using FoodDelivery.Application.Contracts.Dishes;
using FoodDelivery.Domain;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Прикладной сервис управления блюдами.
/// </summary>
/// <param name="dishRepository">Репозиторий блюд.</param>
/// <param name="categoryRepository">Репозиторий категорий для проверки и загрузки связей.</param>
/// <param name="orderRepository">Репозиторий заказов для проверки ссылочной целостности.</param>
/// <param name="mapper">Маппер сущностей и DTO.</param>
public class DishService(
    IRepository<Dish, int> dishRepository,
    IRepository<Category, int> categoryRepository,
    IOrderRepository orderRepository,
    IMapper mapper) : IDishService
{
    /// <inheritdoc />
    public DishDto Create(DishCreateUpdateDto dto)
    {
        var category = categoryRepository.GetById(dto.CategoryId)
            ?? throw new KeyNotFoundException($"Категория с идентификатором {dto.CategoryId} не найдена.");

        var entity = mapper.Map<Dish>(dto);
        entity.Id = dishRepository.GenerateNextId();
        entity.Category = category;

        var created = dishRepository.Add(entity);
        return mapper.Map<DishDto>(created);
    }

    /// <inheritdoc />
    public DishDto Get(int id)
    {
        var entity = dishRepository.GetById(id)
            ?? throw new KeyNotFoundException($"Блюдо с идентификатором {id} не найдено.");

        return mapper.Map<DishDto>(entity);
    }

    /// <inheritdoc />
    public IReadOnlyList<DishDto> GetAll()
    {
        var entities = dishRepository.GetAll();
        return mapper.Map<List<DishDto>>(entities);
    }

    /// <inheritdoc />
    public DishDto Update(int id, DishCreateUpdateDto dto)
    {
        var existing = dishRepository.GetById(id)
            ?? throw new KeyNotFoundException($"Блюдо с идентификатором {id} не найдено.");

        var category = categoryRepository.GetById(dto.CategoryId)
            ?? throw new KeyNotFoundException($"Категория с идентификатором {dto.CategoryId} не найдена.");

        mapper.Map(dto, existing);
        existing.Id = id;
        existing.Category = category;

        var updated = dishRepository.Update(id, existing)
            ?? throw new KeyNotFoundException($"Блюдо с идентификатором {id} не найдено.");

        return mapper.Map<DishDto>(updated);
    }

    /// <inheritdoc />
    public void Delete(int id)
    {
        if (dishRepository.GetById(id) is null)
        {
            throw new KeyNotFoundException($"Блюдо с идентификатором {id} не найдено.");
        }

        if (orderRepository.GetAll().Any(order => order.Items.Any(item => item.DishId == id)))
        {
            throw new InvalidOperationException(
                $"Невозможно удалить блюдо с идентификатором {id}, так как оно присутствует в существующих заказах.");
        }

        dishRepository.Delete(id);
    }
}
