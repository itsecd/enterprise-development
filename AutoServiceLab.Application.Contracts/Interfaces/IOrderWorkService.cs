namespace AutoServiceLab.Application.Contracts.Interfaces;

public interface IOrderWorkService
{
    /// <summary>
    /// Добавить работу в заказ
    /// </summary>
    public Task AddWorkToOrderAsync(int orderId, int workTypeId);

    /// <summary>
    /// Удалить работу из заказа
    /// </summary>
    public Task RemoveWorkFromOrderAsync(int orderId, int workTypeId);
}
