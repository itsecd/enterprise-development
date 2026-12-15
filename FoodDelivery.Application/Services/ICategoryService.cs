using FoodDelivery.Contracts.Categories;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Интерфейс сервиса управления категориями блюд.
/// </summary>
public interface ICategoryService
{
    public Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);
    public Task<CategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<CategoryDto> CreateAsync(CategoryCreateUpdateDto dto, CancellationToken cancellationToken = default);
    public Task<bool> UpdateAsync(int id, CategoryCreateUpdateDto dto, CancellationToken cancellationToken = default);
    public Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}