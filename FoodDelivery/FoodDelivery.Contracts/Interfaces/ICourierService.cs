using FoodDelivery.Contracts.Dtos;

namespace FoodDelivery.Contracts.Interfaces;

/// <summary>
/// Интерфейс сервиса управления курьерами
/// </summary>
public interface ICourierService : ICrudService<CourierDto, CreateCourierDto>;