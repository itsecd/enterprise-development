using FoodDelivery.Application.Contracts.Dishes;
using FoodDelivery.Domain;
using FoodDelivery.Domain.Repositories;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Асинхронный прикладной сервис управления блюдами.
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
    public async Task<DishDto> CreateAsync(DishCreateUpdateDto dto)
    {
        var category = await categoryRepository.GetByIdAsync(dto.CategoryId)
            ?? throw new KeyNotFoundException($"Категория с идентификатором {dto.CategoryId} не найдена.");

        var entity = mapper.Map<Dish>(dto);
        entity.Category = category;

        var created = await dishRepository.AddAsync(entity);
        return mapper.Map<DishDto>(created);
    }

    /// <inheritdoc />
    public async Task<DishDto> GetAsync(int id)
    {
        var entity = await dishRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Блюдо с идентификатором {id} не найдено.");

        return mapper.Map<DishDto>(entity);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DishDto>> GetAllAsync()
    {
        var entities = await dishRepository.GetAllAsync();
        return mapper.Map<List<DishDto>>(entities);
    }

    /// <inheritdoc />
    public async Task<DishDto> UpdateAsync(int id, DishCreateUpdateDto dto)
    {
        var existing = await dishRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Блюдо с идентификатором {id} не найдено.");

        var category = await categoryRepository.GetByIdAsync(dto.CategoryId)
            ?? throw new KeyNotFoundException($"Категория с идентификатором {dto.CategoryId} не найдена.");

        mapper.Map(dto, existing);
        existing.Id = id;
        existing.Category = category;

        var updated = await dishRepository.UpdateAsync(id, existing);
        return mapper.Map<DishDto>(updated);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id)
    {
        if (await dishRepository.GetByIdAsync(id) is null)
        {
            throw new KeyNotFoundException($"Блюдо с идентификатором {id} не найдено.");
        }

        var orders = await orderRepository.GetAllAsync();
        if (orders.Any(order => order.Items.Any(item => item.DishId == id)))
        {
            throw new InvalidOperationException(
                $"Невозможно удалить блюдо с идентификатором {id}, так как оно присутствует в существующих заказах.");
        }

        await dishRepository.DeleteAsync(id);
    }
}
