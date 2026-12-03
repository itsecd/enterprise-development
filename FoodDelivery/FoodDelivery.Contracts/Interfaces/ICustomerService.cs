using FoodDelivery.Contracts.Dtos;

namespace FoodDelivery.Contracts.Interfaces;

/// <summary>
/// Интерфейс сервиса управления клиентами
/// </summary>
public interface ICustomerService : ICrudService<CustomerDto, CreateCustomerDto>;