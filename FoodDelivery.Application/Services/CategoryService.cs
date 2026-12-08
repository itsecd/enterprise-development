using FoodDelivery.Application.Contracts.Categories;
using FoodDelivery.Domain;
using FoodDelivery.Domain.Repositories;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Асинхронный прикладной сервис управления категориями блюд.
/// </summary>
/// <param name="categoryRepository">Репозиторий категорий.</param>
/// <param name="dishRepository">Репозиторий блюд для проверки ссылочной целостности.</param>
/// <param name="mapper">Маппер сущностей и DTO.</param>
public class CategoryService(
    IRepository<Category, int> categoryRepository,
    IRepository<Dish, int> dishRepository,
    IMapper mapper) : ICategoryService
{
    /// <inheritdoc />
    public async Task<CategoryDto> CreateAsync(CategoryCreateUpdateDto dto)
    {
        var entity = mapper.Map<Category>(dto);
        var created = await categoryRepository.AddAsync(entity);
        return mapper.Map<CategoryDto>(created);
    }

    /// <inheritdoc />
    public async Task<CategoryDto> GetAsync(int id)
    {
        var entity = await categoryRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Категория с идентификатором {id} не найдена.");

        return mapper.Map<CategoryDto>(entity);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync()
    {
        var entities = await categoryRepository.GetAllAsync();
        return mapper.Map<List<CategoryDto>>(entities);
    }

    /// <inheritdoc />
    public async Task<CategoryDto> UpdateAsync(int id, CategoryCreateUpdateDto dto)
    {
        var existing = await categoryRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Категория с идентификатором {id} не найдена.");

        mapper.Map(dto, existing);
        existing.Id = id;

        var updated = await categoryRepository.UpdateAsync(id, existing);
        return mapper.Map<CategoryDto>(updated);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id)
    {
        if (await categoryRepository.GetByIdAsync(id) is null)
        {
            throw new KeyNotFoundException($"Категория с идентификатором {id} не найдена.");
        }

        var dishes = await dishRepository.GetAllAsync();
        if (dishes.Any(dish => dish.CategoryId == id))
        {
            throw new InvalidOperationException(
                $"Невозможно удалить категорию с идентификатором {id}, так как на неё ссылаются существующие блюда.");
        }

        await categoryRepository.DeleteAsync(id);
    }
}
