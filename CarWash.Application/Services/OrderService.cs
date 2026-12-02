using CarWash.Application.Contracts;
using CarWash.Application.Contracts.Orders;
using CarWash.Domain;
using CarWash.Domain.Entities;

namespace CarWash.Application.Services;

/// <summary>
/// Служба для CRUD-операций над заказами
/// </summary>
public class OrderService(
    IRepository<Order, int> orderRepository,
    IRepository<Car, int> carRepository,
    IRepository<CarWashProcedure, int> procedureRepository)
    : IApplicationService<OrderDto, OrderCreateUpdateDto, int>
{
    public async Task<OrderDto> Create(OrderCreateUpdateDto dto)
    {
        var car = await carRepository.Read(dto.CarId)
            ?? throw new KeyNotFoundException(
                $"Автомобиль с Id {dto.CarId} не найден");

        var procedure = await procedureRepository.Read(dto.ProcedureId)
            ?? throw new KeyNotFoundException(
                $"Процедура с Id {dto.ProcedureId} не найдена");

        var order = new Order
        {
            CarId = car.Id,
            Car = car,
            ProcedureId = procedure.Id,
            Procedure = procedure,
            StartTime = dto.StartTime,
            WashBoxNumber = dto.WashBoxNumber
        };

        return MapToDto(await orderRepository.Create(order));
    }

    public async Task<OrderDto?> Get(int dtoId)
    {
        var order = await orderRepository.Read(dtoId);

        return order is null ? null : MapToDto(order);
    }

    public async Task<IList<OrderDto>> GetAll()
    {
        var orders = await orderRepository.ReadAll();

        return orders
            .Select(MapToDto)
            .ToList();
    }

    public async Task<OrderDto> Update(OrderCreateUpdateDto dto, int dtoId)
    {
        var car = await carRepository.Read(dto.CarId)
            ?? throw new KeyNotFoundException(
                $"Автомобиль с Id {dto.CarId} не найден");

        var procedure = await procedureRepository.Read(dto.ProcedureId)
            ?? throw new KeyNotFoundException(
                $"Процедура с Id {dto.ProcedureId} не найдена");

        var order = new Order
        {
            Id = dtoId,
            CarId = car.Id,
            Car = car,
            ProcedureId = procedure.Id,
            Procedure = procedure,
            StartTime = dto.StartTime,
            WashBoxNumber = dto.WashBoxNumber
        };

        var updatedOrder = await orderRepository.Update(order);
        return MapToDto(updatedOrder);
    }

    public Task<bool> Delete(int dtoId) => orderRepository.Delete(dtoId);

    private static OrderDto MapToDto(Order order)
    {
        return new OrderDto(
            order.Id,
            order.CarId,
            order.ProcedureId,
            order.StartTime,
            order.WashBoxNumber);
    }
}