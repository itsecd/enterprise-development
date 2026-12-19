using FoodDelivery.Contracts;

namespace FoodDelivery.Application;

public interface IDishService
{
    Task<IReadOnlyList<DishDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<DishDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<DishDto> CreateAsync(DishCreateUpdateDto dto, CancellationToken cancellationToken);

    Task UpdateAsync(int id, DishCreateUpdateDto dto, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
