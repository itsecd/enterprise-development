using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Application.Repositories;
using EnterpriseDevelopment.Contracts.DTOs.Categories;
using EnterpriseDevelopment.Domain.Entities;

namespace EnterpriseDevelopment.Application.Services;

/// <summary>
/// Сервис для управления категориями блюд
/// </summary>
public class CategoryService(
    ICategoryRepository repository,
    IDishRepository dishRepository) : ICategoryService
{
    /// <summary>
    /// Асинхронно получает все категории блюд
    /// </summary>
    /// <returns>Коллекция категорий блюд</returns>
    public async Task<List<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await repository.GetAllAsync(cancellationToken);

        return categories.Select(ToDto).ToList();
    }

    /// <summary>
    /// Асинхронно получает категорию по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор категории</param>
    /// <returns>Данные категории или null</returns>
    public async Task<CategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await repository.GetByIdAsync(id, cancellationToken);

        return category is null ? null : ToDto(category);
    }

    /// <summary>
    /// Асинхронно создаёт новую категорию блюд
    /// </summary>
    /// <param name="dto">Данные новой категории</param>
    /// <returns>Данные созданной категории</returns>
    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto, CancellationToken cancellationToken = default)
    {
        Validate(dto.Name);

        var category = new DishCategory
        {
            Name = dto.Name
        };

        var createdCategory = await repository.AddAsync(category, cancellationToken);

        return ToDto(createdCategory);
    }

    /// <summary>
    /// Асинхронно обновляет существующую категорию
    /// </summary>
    /// <param name="id">Идентификатор категории</param>
    /// <param name="dto">Новые данные категории</param>
    /// <returns>true, если категория обновлена, иначе false</returns>
    public async Task<bool> UpdateAsync(int id, UpdateCategoryDto dto, CancellationToken cancellationToken = default)
    {
        var category = await repository.GetByIdAsync(id, cancellationToken);

        if (category is null)
        {
            return false;
        }

        Validate(dto.Name);

        category.Name = dto.Name;

        await repository.UpdateAsync(category, cancellationToken);

        return true;
    }

    /// <summary>
    /// Асинхронно удаляет категорию блюд
    /// </summary>
    /// <param name="id">Идентификатор категории</param>
    /// <returns>true, если категория существовала, иначе false</returns>
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await repository.GetByIdAsync(id, cancellationToken);

        if (category is null)
        {
            return false;
        }

        var dishes = await dishRepository.GetAllAsync(cancellationToken);

        if (dishes.Any(dish => dish.CategoryId == id))
        {
            throw new InvalidOperationException(
                "Нельзя удалить категорию, к которой привязаны блюда");
        }

        await repository.DeleteAsync(category, cancellationToken);

        return true;
    }

    private static CategoryDto ToDto(DishCategory category)
    {
        return new CategoryDto(
            category.Id,
            category.Name);
    }

    private static void Validate(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Название категории не может быть пустым");
        }
    }
}
