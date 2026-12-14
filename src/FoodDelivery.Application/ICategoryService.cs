using FoodDelivery.Contracts;

namespace FoodDelivery.Application;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<CategoryDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<CategoryDto> CreateAsync(CategoryDto dto, CancellationToken cancellationToken);

    Task UpdateAsync(int id, CategoryDto dto, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
