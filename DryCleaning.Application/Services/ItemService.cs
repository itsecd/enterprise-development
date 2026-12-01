using System.ComponentModel.DataAnnotations;
using DryCleaning.Contracts.Dto;
using DryCleaning.Contracts.Exceptions;
using DryCleaning.Contracts.Interfaces;
using DryCleaning.Domain;
using DryCleaning.Domain.Interfaces;

namespace DryCleaning.Application.Services;

/// <summary>Реализация сервиса изделий.</summary>
public class ItemService(
    IItemRepository itemRepository,
    IItemCategoryRepository categoryRepository,
    IOrderRepository orderRepository) : IItemService
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<ItemDto>> GetAllAsync()
    {
        var items = await itemRepository.GetAllAsync();
        return [.. items.Select(MapToDto)];
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<ItemDto>?> GetByCategoryIdAsync(int categoryId)
    {
        var category = await categoryRepository.GetByIdAsync(categoryId);
        if (category is null) return null;
        var items = await itemRepository.GetByCategoryIdAsync(categoryId);
        return [.. items.Select(MapToDto)];
    }

    /// <inheritdoc/>
    public async Task<ItemDto?> GetByIdAsync(int id)
    {
        var item = await itemRepository.GetByIdAsync(id);
        return item is null ? null : MapToDto(item);
    }

    /// <inheritdoc/>
    public async Task<ItemDto> AddAsync(ItemEditDto item)
    {
        RequestValidator.Validate(item);
        var category = await categoryRepository.GetByIdAsync(item.CategoryId) ?? throw new ValidationException("Категория не найдена");
        var created = await itemRepository.AddAsync(new Item { Name = item.Name, Material = item.Material, Category = category });
        return MapToDto(created);
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateAsync(int id, ItemEditDto item)
    {
        RequestValidator.Validate(item);
        var existing = await itemRepository.GetByIdAsync(id);
        if (existing == null) return false;
        var category = await categoryRepository.GetByIdAsync(item.CategoryId) ?? throw new ValidationException("Категория не найдена");
        var updated = new Item { ItemId = id, Name = item.Name, Material = item.Material, Category = category };
        return await itemRepository.UpdateAsync(updated);
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(int id)
    {
        var item = await itemRepository.GetByIdAsync(id);
        if (item is null) return false;
        if (await orderRepository.HasOrdersForItemAsync(id))
            throw new ItemHasOrdersException(id);
        return await itemRepository.DeleteAsync(id);
    }

    private static ItemDto MapToDto(Item item) => new() { ItemId = item.ItemId, Name = item.Name, Material = item.Material, Category = new ItemCategoryDto { CategoryId = item.Category.CategoryId, CategoryName = item.Category.CategoryName, RecommendedCleaningType = item.Category.RecommendedCleaningType, Price = item.Category.Price } };
}
