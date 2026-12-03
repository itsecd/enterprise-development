using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Seeds;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EntityFrameworkCore.Context;

/// <summary>
/// Настраивает первоначальное заполнение базы данных
/// </summary>
internal static class DbSeed
{
    /// <summary>
    /// Добавляет исходные данные в модель базы данных
    /// </summary>
    /// <param name="modelBuilder">Построитель модели базы данных</param>
    public static void Seed(ModelBuilder modelBuilder)
    {
        var seed = new DataSeed();

        modelBuilder.Entity<Customer>().HasData(
            seed.Customers.Select(x => new
            {
                x.Id,
                x.Name,
                x.Phone,
                x.DeliveryAddress
            }));

        modelBuilder.Entity<Restaurant>().HasData(
            seed.Restaurants.Select(x => new
            {
                x.Id,
                x.Name,
                x.Address,
                x.Rating,
                x.WorkingHours,
                x.IsActive
            }));

        modelBuilder.Entity<DishCategory>().HasData(
            seed.DishCategories.Select(x => new
            {
                x.Id,
                x.Name
            }));

        modelBuilder.Entity<Dish>().HasData(
            seed.Dishes.Select(x => new
            {
                x.Id,
                x.RestaurantId,
                x.Name,
                x.CategoryId,
                x.Weight,
                x.Price
            }));

        modelBuilder.Entity<Courier>().HasData(
            seed.Couriers.Select(x => new
            {
                x.Id,
                x.FullName,
                x.Phone,
                x.Vehicle,
                x.IsActive
            }));

        modelBuilder.Entity<Order>().HasData(
            seed.Orders.Select(x => new
            {
                x.Id,
                x.CustomerId,
                x.RestaurantId,
                x.CourierId,
                x.OrderTime,
                x.DeliveryTime,
                x.DeliveryAddress,
                x.TotalAmount,
                x.Status,
                x.PaymentMethod,
                x.Comment
            }));
    }
}