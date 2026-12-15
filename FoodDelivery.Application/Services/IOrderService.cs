using FoodDelivery.Contracts.Orders;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Интерфейс сервиса управления заказами.
/// </summary>
public interface IOrderService
{
    public Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default);
    public Task<OrderDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<OrderDto> CreateAsync(OrderCreateUpdateDto dto, CancellationToken cancellationToken = default);
    public Task<bool> UpdateAsync(int id, OrderCreateUpdateDto dto, CancellationToken cancellationToken = default);
    public Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}