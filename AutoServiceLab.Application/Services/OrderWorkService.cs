using AutoServiceLab.Application.Contracts.Interfaces;
using AutoServiceLab.Domain.Entities;
using AutoServiceLab.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace AutoServiceLab.Application.Services;

public class OrderWorkService(
    IServiceOrderRepository repository,
    IWorkTypeRepository workTypeRepository,
    IOrderWorkRepository orderWorkRepository,
    ILogger<OrderWorkService> logger) : IOrderWorkService
{
    /// <inheritdoc />
    public async Task AddWorkToOrderAsync(int orderId, int workTypeId)
    {
        logger.LogInformation("Добавление работы с ID {WorkTypeId} в заказ с ID: {OrderId}", workTypeId, orderId);
        var order = await repository.GetAsync(orderId)
            ?? throw new KeyNotFoundException($"Заказ с ID {orderId} не найден");

        var workType = await workTypeRepository.GetAsync(workTypeId)
            ?? throw new KeyNotFoundException($"Работа с ID {workTypeId} не найдена");

        if (order.OrderWorks.Any(ow => ow.WorkTypeId == workTypeId))
            throw new InvalidOperationException($"Работа {workTypeId} уже добавлена");

        var orderWork = new OrderWork
        {
            ServiceOrderId = orderId,
            WorkTypeId = workTypeId,
            ServiceOrder = order,
            WorkType = workType
        };

        await orderWorkRepository.AddAsync(orderWork);
    }

    /// <inheritdoc />
    public async Task RemoveWorkFromOrderAsync(int orderId, int workTypeId)
    {
        logger.LogInformation("Удаление работы с ID {WorkTypeId} из заказа с ID: {OrderId}", workTypeId, orderId);
        var order = await repository.GetAsync(orderId)
            ?? throw new KeyNotFoundException($"Заказ с ID {orderId} не найден");

        var orderWork = order.OrderWorks.FirstOrDefault(ow => ow.WorkTypeId == workTypeId)
            ?? throw new KeyNotFoundException($"Работа {workTypeId} не найдена в заказе {orderId}");

        await orderWorkRepository.DeleteAsync(orderWork.Id);
    }
}
