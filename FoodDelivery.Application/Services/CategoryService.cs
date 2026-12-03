using FoodDelivery.Application.Abstractions;
using FoodDelivery.Application.Contracts.Categories;
using FoodDelivery.Domain;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Прикладной сервис управления категориями блюд.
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
    public CategoryDto Create(CategoryCreateUpdateDto dto)
    {
        var entity = mapper.Map<Category>(dto);
        entity.Id = categoryRepository.GenerateNextId();

        var created = categoryRepository.Add(entity);
        return mapper.Map<CategoryDto>(created);
    }

    /// <inheritdoc />
    public CategoryDto Get(int id)
    {
        var entity = categoryRepository.GetById(id)
            ?? throw new KeyNotFoundException($"Категория с идентификатором {id} не найдена.");

        return mapper.Map<CategoryDto>(entity);
    }

    /// <inheritdoc />
    public IReadOnlyList<CategoryDto> GetAll()
    {
        var entities = categoryRepository.GetAll();
        return mapper.Map<List<CategoryDto>>(entities);
    }

    /// <inheritdoc />
    public CategoryDto Update(int id, CategoryCreateUpdateDto dto)
    {
        var existing = categoryRepository.GetById(id)
            ?? throw new KeyNotFoundException($"Категория с идентификатором {id} не найдена.");

        mapper.Map(dto, existing);
        existing.Id = id;

        var updated = categoryRepository.Update(id, existing)
            ?? throw new KeyNotFoundException($"Категория с идентификатором {id} не найдена.");

        return mapper.Map<CategoryDto>(updated);
    }

    /// <inheritdoc />
    public void Delete(int id)
    {
        if (categoryRepository.GetById(id) is null)
        {
            throw new KeyNotFoundException($"Категория с идентификатором {id} не найдена.");
        }

        if (dishRepository.GetAll().Any(dish => dish.CategoryId == id))
        {
            throw new InvalidOperationException(
                $"Невозможно удалить категорию с идентификатором {id}, так как на неё ссылаются существующие блюда.");
        }

        categoryRepository.Delete(id);
    }
}
