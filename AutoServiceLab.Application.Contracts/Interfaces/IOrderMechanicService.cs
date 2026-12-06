namespace AutoServiceLab.Application.Contracts.Interfaces;

public interface IOrderMechanicService
{
    /// <summary>
    /// Добавить механика в заказ
    /// </summary>
    public Task AddMechanicToOrderAsync(int orderId, int mechanicId);

    /// <summary>
    /// Удалить механика из заказа
    /// </summary>
    public Task RemoveMechanicFromOrderAsync(int orderId, int mechanicId);
}
