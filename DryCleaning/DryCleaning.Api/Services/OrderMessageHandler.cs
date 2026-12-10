using DryCleaning.Contracts.Dtos;
using DryCleaning.Domain.Models;
using DryCleaning.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Api.Services;

/// <summary>
/// Реализация обработчика заказов: проверяет/создаёт клиента и изделие и сохраняет заказ в БД
/// </summary>
public class OrderMessageHandler(
    DryCleaningDbContext dbContext,
    ILogger<OrderMessageHandler> logger) : IOrderMessageHandler
{
    /// <inheritdoc />
    public async Task HandleAsync(OrderMessageDto dto, CancellationToken ct = default)
    {
        var client = await dbContext.Clients.FirstOrDefaultAsync(
            c => c.FullName == dto.ClientName && c.PhoneNumber == dto.ClientPhoneNumber, ct);

        if (client is null)
        {
            client = new Client
            {
                FullName = dto.ClientName,
                PhoneNumber = dto.ClientPhoneNumber
            };
            dbContext.Clients.Add(client);
        }

        var item = await dbContext.Items.FirstOrDefaultAsync(i => i.Name == dto.ItemName, ct);
        if (item is null)
        {
            var category = await dbContext.Categories.FirstAsync(ct);
            item = new Item
            {
                Name = dto.ItemName,
                Material = "Смешанный",
                CategoryId = category.Id,
                Category = category
            };
            dbContext.Items.Add(item);
        }

        var order = new Order
        {
            Client = client,
            Item = item,
            AcceptDate = dto.AcceptDate,
            ExeDays = dto.ExeDays,
            Status = Enum.IsDefined(typeof(Status), dto.Status) ? (Status)dto.Status : Status.Accept
        };

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync(ct);

        logger.LogInformation(
            "Новый заказ Id={OrderId} сохранён в MySQL: {ClientName} ({Phone}) — {ItemName}",
            order.Id, client.FullName, client.PhoneNumber, item.Name);
    }
}
