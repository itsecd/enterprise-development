using AutoServiceLab.Application.Contracts.Interfaces;
using AutoServiceLab.Domain.Entities;
using AutoServiceLab.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace AutoServiceLab.Application.Services;

public class OrderMechanicService(
    IServiceOrderRepository repository,
    IMechanicRepository mechanicRepository,
    IOrderMechanicRepository orderMechanicRepository,
    ILogger<OrderMechanicService> logger) : IOrderMechanicService
{
    /// <inheritdoc />
    public async Task AddMechanicToOrderAsync(int orderId, int mechanicId)
    {
        logger.LogInformation("Добавление механика с ID {MechanicId} в заказ с ID: {OrderId}", mechanicId, orderId);
        var order = await repository.GetAsync(orderId)
            ?? throw new KeyNotFoundException($"Заказ с ID {orderId} не найден");

        var mechanic = await mechanicRepository.GetAsync(mechanicId)
            ?? throw new KeyNotFoundException($"Механик с ID {mechanicId} не найден");

        if (order.OrderMechanics.Any(om => om.MechanicId == mechanicId))
            throw new InvalidOperationException($"Механик {mechanicId} уже назначен");

        var orderMechanic = new OrderMechanic
        {
            ServiceOrderId = orderId,
            MechanicId = mechanicId,
            ServiceOrder = order,
            Mechanic = mechanic
        };

        await orderMechanicRepository.AddAsync(orderMechanic);
    }

    /// <inheritdoc />
    public async Task RemoveMechanicFromOrderAsync(int orderId, int mechanicId)
    {
        logger.LogInformation("Удаление механика с ID {MechanicId} из заказа с ID: {OrderId}", mechanicId, orderId);
        var order = await repository.GetAsync(orderId)
            ?? throw new KeyNotFoundException($"Заказ с ID {orderId} не найден");

        var orderMechanic = order.OrderMechanics.FirstOrDefault(om => om.MechanicId == mechanicId)
            ?? throw new KeyNotFoundException($"Механик {mechanicId} не назначен на заказ {orderId}");

        await orderMechanicRepository.DeleteAsync(orderMechanic.Id);
    }
}
