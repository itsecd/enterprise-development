using CarWash.Contracts.Messaging;

namespace CarWash.Contracts.Interfaces;

/// <summary>
/// Сервис обработки контрактов заказов, полученных от генератора
/// </summary>
public interface IOrderContractService
{
    /// <summary>
    /// Сохраняет заказ из контракта: находит или создаёт клиента, автомобиль и услугу, затем создаёт заказ
    /// </summary>
    /// <param name="contract">Контракт заказа</param>
    /// <returns>ID созданного заказа</returns>
    /// <exception cref="System.ComponentModel.DataAnnotations.ValidationException">Контракт не прошёл валидацию</exception>
    public Task<int> ImportAsync(OrderContract contract);
}
