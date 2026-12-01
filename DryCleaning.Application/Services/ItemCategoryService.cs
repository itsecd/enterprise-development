using DryCleaning.Contracts.Dto;
using DryCleaning.Contracts.Exceptions;
using DryCleaning.Contracts.Interfaces;
using DryCleaning.Domain;
using DryCleaning.Domain.Enum;
using DryCleaning.Domain.Interfaces;

namespace DryCleaning.Application.Services;

/// <summary>Реализация сервиса категорий изделий.</summary>
public class ItemCategoryService(
    IItemCategoryRepository repository,
    IItemRepository itemRepository,
    IOrderRepository orderRepository) : IItemCategoryService
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<ItemCategoryDto>> GetAllAsync()
    {
        var categories = await repository.GetAllAsync();
        return [.. categories.Select(MapToDto)];
    }

    /// <inheritdoc/>
    public async Task<ItemCategoryDto?> GetByIdAsync(int id)
    {
        var category = await repository.GetByIdAsync(id);
        return category is null ? null : MapToDto(category);
    }

    /// <inheritdoc/>
    public async Task<ItemCategoryDto> AddAsync(ItemCategoryEditDto category)
    {
        RequestValidator.Validate(category);
        var newCategory = new ItemCategory { CategoryName = category.CategoryName, RecommendedCleaningType = category.RecommendedCleaningType, Price = category.Price };
        var created = await repository.AddAsync(newCategory);
        return MapToDto(created);
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateAsync(int id, ItemCategoryEditDto category)
    {
        RequestValidator.Validate(category);
        var updated = new ItemCategory { CategoryId = id, CategoryName = category.CategoryName, RecommendedCleaningType = category.RecommendedCleaningType, Price = category.Price };
        return await repository.UpdateAsync(updated);
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(int id)
    {
        var category = await repository.GetByIdAsync(id);
        if (category is null) return false;
        if (await itemRepository.HasItemsForCategoryAsync(id))
            throw new CategoryHasItemsException(id);
        return await repository.DeleteAsync(id);
    }

    /// <inheritdoc/>
    public async Task<CategoryPopularityDto> GetPopularityAsync(DateTime end)
    {
        if (end.Year <= 1) throw new ArgumentOutOfRangeException(nameof(end), "Некорректная дата окончания.");
        var start = end.AddYears(-1);
        var categories = await repository.GetAllAsync();
        var orders = await orderRepository.GetAllAsync();

        var periodOrders = orders
            .Where(order => order.AcceptDate >= start && order.AcceptDate < end && order.Status != OrderStatus.Cancelled)
            .ToList();

        var entries = categories
            .Select(category => new CategoryPopularityEntryDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                ItemCount = periodOrders.Count(order => order.Item.Category.CategoryId == category.CategoryId)
            })
            .ToList();

        return new CategoryPopularityDto
        {
            MostPopular = [.. entries.OrderByDescending(e => e.ItemCount).ThenBy(e => e.CategoryName, StringComparer.Ordinal).ThenBy(e => e.CategoryId).Take(5)],
            LeastPopular = [.. entries.OrderBy(e => e.ItemCount).ThenBy(e => e.CategoryName, StringComparer.Ordinal).ThenBy(e => e.CategoryId).Take(5)]
        };
    }

    private static ItemCategoryDto MapToDto(ItemCategory category) => new() { CategoryId = category.CategoryId, CategoryName = category.CategoryName, RecommendedCleaningType = category.RecommendedCleaningType, Price = category.Price };
}
