using FoodDelivery.Application;
using FoodDelivery.Contracts;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure;

public sealed class DeliveryImporter(
    FoodDeliveryDbContext context,
    IClientService clients,
    IRestaurantService restaurants,
    ICategoryService categories,
    IDishService dishes,
    IOrderService orders,
    IOrderItemService items)
{
    public Task ImportAsync(GeneratedDelivery delivery, CancellationToken cancellationToken)
    {
        return context.Database.CreateExecutionStrategy().ExecuteAsync(async token =>
        {
            context.ChangeTracker.Clear();
            await using var transaction = await context.Database.BeginTransactionAsync(token);

            // Повторная отправка возможна, если подтверждение потерялось после фиксации транзакции.
            var inserted = await context.Database.ExecuteSqlInterpolatedAsync(
                $"INSERT INTO processed_deliveries (id) VALUES ({delivery.MessageId}) ON CONFLICT DO NOTHING", token);
            if (inserted == 0)
                return;

            var client = await clients.CreateAsync(delivery.Client, token);
            var restaurant = await restaurants.CreateAsync(delivery.Restaurant, token);
            var category = await categories.CreateAsync(delivery.Category, token);
            var dish = await dishes.CreateAsync(delivery.Dish with
            {
                RestaurantId = restaurant.Id,
                CategoryId = category.Id
            }, token);
            var order = await orders.CreateAsync(delivery.Order with
            {
                ClientId = client.Id,
                RestaurantId = restaurant.Id
            }, token);
            await items.CreateAsync(delivery.Item with { OrderId = order.Id, DishId = dish.Id }, token);
            await transaction.CommitAsync(token);
        }, cancellationToken);
    }
}
