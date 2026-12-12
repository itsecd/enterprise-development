using System.ComponentModel.DataAnnotations;
using DryCleaning.Contracts.Dto;
using DryCleaning.Contracts.Interfaces;
using DryCleaning.Domain;
using DryCleaning.Domain.Enum;
using DryCleaning.Domain.Interfaces;

namespace DryCleaning.Application.Services;

/// <summary>Реализация сервиса заказов.</summary>
public class OrderService(
    IOrderRepository orderRepository,
    IClientRepository clientRepository,
    IItemRepository itemRepository) : IOrderService
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<OrderDto>> GetAllAsync()
    {
        var orders = await orderRepository.GetAllAsync();
        return [.. orders.Select(MapToDto)];
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<OrderDto>?> GetByClientIdAsync(int clientId)
    {
        var client = await clientRepository.GetByIdAsync(clientId);
        if (client is null) return null;
        var orders = await orderRepository.GetByClientIdAsync(clientId);
        return [.. orders.Select(MapToDto)];
    }

    /// <inheritdoc/>
    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        var order = await orderRepository.GetByIdAsync(id);
        return order is null ? null : MapToDto(order);
    }

    /// <inheritdoc/>
    public async Task<OrderDto> AddAsync(OrderCreateDto order)
    {
        RequestValidator.Validate(order);
        var client = await clientRepository.GetByIdAsync(order.ClientId) ?? throw new ValidationException("Клиент не найден");
        var item = await itemRepository.GetByIdAsync(order.ItemId) ?? throw new ValidationException("Изделие не найдено");

        var newOrder = new Order
        {
            Client = client,
            Item = item,
            ProcessingDays = order.ProcessingDays,
            Status = OrderStatus.Accepted,
            AcceptDate = DateTime.UtcNow,
            CompletedDate = null
        };
        var created = await orderRepository.AddAsync(newOrder);
        return MapToDto(created);
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateAsync(int id, OrderEditDto order)
    {
        RequestValidator.Validate(order);
        var existing = await orderRepository.GetByIdAsync(id);
        if (existing is null) return false;

        var completedDate = ValidateCompletedDate(order, existing.AcceptDate);
        var client = await clientRepository.GetByIdAsync(order.ClientId) ?? throw new ValidationException("Клиент не найден");
        var item = await itemRepository.GetByIdAsync(order.ItemId) ?? throw new ValidationException("Изделие не найдено");

        var updated = new Order
        {
            Id = id,
            Client = client,
            Item = item,
            Status = order.Status,
            ProcessingDays = order.ProcessingDays,
            AcceptDate = existing.AcceptDate,
            CompletedDate = completedDate
        };
        return await orderRepository.UpdateAsync(updated);
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(int id) => await orderRepository.DeleteAsync(id);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<OrderDto>> GetInProgressAsync()
    {
        var orders = await orderRepository.GetAllAsync();
        return [.. orders
            .Where(order => order.Status == OrderStatus.InProgress)
            .OrderBy(order => order.AcceptDate)
            .ThenBy(order => order.Id)
            .Select(MapToDto)];
    }

    private static OrderDto MapToDto(Order order) => new()
    {
        Id = order.Id,
        Client = new ClientDto { ClientId = order.Client.ClientId, FullName = order.Client.FullName, PhoneNumber = order.Client.PhoneNumber },
        Item = new ItemDto { ItemId = order.Item.ItemId, Name = order.Item.Name, Material = order.Item.Material, Category = new ItemCategoryDto { CategoryId = order.Item.Category.CategoryId, CategoryName = order.Item.Category.CategoryName, RecommendedCleaningType = order.Item.Category.RecommendedCleaningType, Price = order.Item.Category.Price } },
        Status = order.Status,
        ProcessingDays = order.ProcessingDays,
        AcceptDate = order.AcceptDate,
        CompletedDate = order.CompletedDate
    };

    private static DateTime? ValidateCompletedDate(OrderEditDto order, DateTime acceptDate)
    {
        var finished = order.Status is OrderStatus.Completed or OrderStatus.Issued;
        if (finished && order.CompletedDate is null) throw new ValidationException("Для завершенного заказа нужна дата завершения");
        if (!finished && order.CompletedDate is not null) throw new ValidationException("У незавершенного заказа не должно быть даты завершения");
        if (order.CompletedDate is not DateTime completed) return null;
        completed = completed.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(completed, DateTimeKind.Utc)
            : completed.ToUniversalTime();
        if (completed < acceptDate) throw new ValidationException("Дата завершения не может быть раньше даты приема");
        return completed;
    }
}
