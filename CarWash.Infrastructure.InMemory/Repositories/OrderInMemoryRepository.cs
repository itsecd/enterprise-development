using CarWash.Domain;
using CarWash.Domain.Data;
using CarWash.Domain.Entities;

namespace CarWash.Infrastructure.InMemory.Repositories;

/// <summary>
/// Имплементация репозитория для заказов
/// </summary>
public class OrderInMemoryRepository(CarWashData data)
    : IRepository<Order, int>
{
    public Task<Order> Create(Order entity)
    {
        entity.Id = data.Orders.Count == 0 ? 1 : data.Orders.Max(order => order.Id) + 1;
        data.Orders.Add(entity);
        entity.Car.Orders.Add(entity);
        entity.Procedure.Orders.Add(entity);

        return Task.FromResult(entity);
    }

    public Task<Order?> Read(int entityId)
    {
        return Task.FromResult<Order?>(
            data.Orders.FirstOrDefault(order => order.Id == entityId));
    }

    public Task<IList<Order>> ReadAll()
    {
        return Task.FromResult<IList<Order>>(
            [.. data.Orders]);
    }

    public Task<Order> Update(Order entity)
    {
        var existingOrder = data.Orders.FirstOrDefault(
            order => order.Id == entity.Id)
            ?? throw new KeyNotFoundException(
                $"Заказ с идентификатором {entity.Id} не найден");

        if (existingOrder.CarId != entity.CarId)
        {
            existingOrder.Car.Orders.Remove(existingOrder);
            entity.Car.Orders.Add(existingOrder);
        }

        if (existingOrder.ProcedureId != entity.ProcedureId)
        {
            existingOrder.Procedure.Orders.Remove(existingOrder);
            entity.Procedure.Orders.Add(existingOrder);
        }

        existingOrder.CarId = entity.CarId;
        existingOrder.Car = entity.Car;
        existingOrder.ProcedureId = entity.ProcedureId;
        existingOrder.Procedure = entity.Procedure;
        existingOrder.StartTime = entity.StartTime;
        existingOrder.WashBoxNumber = entity.WashBoxNumber;

        return Task.FromResult(existingOrder);
    }

    public async Task<bool> Delete(int entityId)
    {
        var order = await Read(entityId);

        if (order is null || !data.Orders.Remove(order))
            return false;

        order.Car.Orders.Remove(order);
        order.Procedure.Orders.Remove(order);

        return true;
    }
}