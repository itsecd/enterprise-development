using DryCleaner.Application.Contracts.Order;

namespace DryCleaner.Application.Contracts.ServiceInterfaces;

/// <summary>
/// Определяет контракт для работы с заказами
/// </summary>
public interface IOrderService : IAplicationService<OrderDto, OrderCreateUpdateDto, int>
{
    /// <summary>
    /// Сохраняет сгенерированные заказы по одному, пропуская некорректные.
    /// </summary>
    /// <param name="contracts">Пакет контрактов заказов.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Количество сохраненных заказов.</returns>
    public Task<int> ReceiveContractList(IList<OrderCreateUpdateDto> contracts, CancellationToken cancellationToken);
}
