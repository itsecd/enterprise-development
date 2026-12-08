using Microsoft.Extensions.Logging;
using FoodDelivery.Contracts.Categories;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Repositories;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Сервис для управления категориями блюд.
/// </summary>
public class CategoryService(IRepository<DishCategory> repository, ILogger<CategoryService> logger) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await repository.GetAllAsync(cancellationToken);
        return [.. categories.Select(c => new CategoryDto(c.Id, c.Name))];
    }

    public async Task<CategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var c = await repository.GetByIdAsync(id, cancellationToken);
        return c is null ? null : new CategoryDto(c.Id, c.Name);
    }

    public async Task<CategoryDto> CreateAsync(CategoryCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new DishCategory
        {
            Name = dto.Name
        };
        var created = await repository.CreateAsync(entity, cancellationToken);
        logger.LogInformation("Создана категория с Id = {Id}", created.Id);
        return new CategoryDto(created.Id, created.Name);
    }

    public async Task<bool> UpdateAsync(int id, CategoryCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await repository.GetByIdAsync(id, cancellationToken);
        if (existing is null) return false;

        existing.Name = dto.Name;
        var result = await repository.UpdateAsync(existing, cancellationToken);
        logger.LogInformation("Обновлена категория с Id = {Id}", id);
        return result;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await repository.DeleteAsync(id, cancellationToken);
        logger.LogInformation("Удалена категория с Id = {Id}", id);
    }
}