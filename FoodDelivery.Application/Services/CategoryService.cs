using FoodDelivery.Application.Contracts.Categories;
using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Сервис управления категориями блюд.
/// </summary>
/// <param name="categoryRepository">Репозиторий категорий.</param>
/// <param name="mapper">Маппер сущностей и DTO.</param>
public sealed class CategoryService(ICategoryRepository categoryRepository, IMapper mapper) : ICategoryService
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<CategoryDto>> GetAll(CancellationToken ct = default)
    {
        var categories = await categoryRepository.GetAllAsync(ct);
        return categories.Select(mapper.Map<CategoryDto>).ToList();
    }

    /// <inheritdoc/>
    public async Task<CategoryDto> Get(int id, CancellationToken ct = default)
    {
        var category = await categoryRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Category with Id {id} not found");

        return mapper.Map<CategoryDto>(category);
    }

    /// <inheritdoc/>
    public async Task<CategoryDto> Create(CategoryCreateUpdateDto dto, CancellationToken ct = default)
    {
        var category = mapper.Map<Category>(dto);
        await categoryRepository.AddAsync(category, ct);
        return mapper.Map<CategoryDto>(category);
    }

    /// <inheritdoc/>
    public async Task<CategoryDto> Update(int id, CategoryCreateUpdateDto dto, CancellationToken ct = default)
    {
        var category = await categoryRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Category with Id {id} not found");

        mapper.Map(dto, category);
        await categoryRepository.SaveChangesAsync(ct);
        return mapper.Map<CategoryDto>(category);
    }

    /// <inheritdoc/>
    public async Task Delete(int id, CancellationToken ct = default)
    {
        var category = await categoryRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Category with Id {id} not found");

        if (await categoryRepository.HasDishesAsync(id, ct))
        {
            throw new InvalidOperationException($"Category with Id {id} is referenced by existing dishes and cannot be deleted.");
        }

        await categoryRepository.RemoveAsync(category, ct);
    }
}
