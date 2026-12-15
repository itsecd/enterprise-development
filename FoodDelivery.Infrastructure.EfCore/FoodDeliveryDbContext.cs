using FoodDelivery.Domain;
using FoodDelivery.Domain.Data;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore;

/// <summary>
/// Контекст базы данных Entity Framework Core для службы доставки еды.
/// </summary>
/// <param name="options">Параметры конфигурации контекста базы данных.</param>
public class FoodDeliveryDbContext(DbContextOptions<FoodDeliveryDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Набор сущностей категорий блюд.
    /// </summary>
    public DbSet<Category> Categories => Set<Category>();

    /// <summary>
    /// Набор сущностей клиентов.
    /// </summary>
    public DbSet<Client> Clients => Set<Client>();

    /// <summary>
    /// Набор сущностей ресторанов.
    /// </summary>
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();

    /// <summary>
    /// Набор сущностей блюд.
    /// </summary>
    public DbSet<Dish> Dishes => Set<Dish>();

    /// <summary>
    /// Набор сущностей заказов.
    /// </summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>
    /// Набор сущностей позиций заказов.
    /// </summary>
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Dish>()
            .HasOne(dish => dish.Category)
            .WithMany()
            .HasForeignKey(dish => dish.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(order => order.Client)
            .WithMany()
            .HasForeignKey(order => order.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(order => order.Restaurant)
            .WithMany()
            .HasForeignKey(order => order.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>()
            .HasOne(item => item.Order)
            .WithMany(order => order.Items)
            .HasForeignKey(item => item.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(item => item.Dish)
            .WithMany()
            .HasForeignKey(item => item.DishId)
            .OnDelete(DeleteBehavior.Restrict);

        var categories = DataSeeder.GetCategories();
        var dishes = DataSeeder.GetDishes(categories);
        var restaurants = DataSeeder.GetRestaurants();
        var clients = DataSeeder.GetClients();
        var orders = DataSeeder.GetOrders(clients, restaurants, dishes);

        modelBuilder.Entity<Category>().HasData(categories);
        modelBuilder.Entity<Restaurant>().HasData(restaurants);
        modelBuilder.Entity<Client>().HasData(clients);

        modelBuilder.Entity<Dish>().HasData(
            dishes.Select(dish => new
            {
                dish.Id,
                dish.Title,
                dish.Weight,
                dish.Price,
                dish.CategoryId
            }));

        modelBuilder.Entity<Order>().HasData(
            orders.Select(order => new
            {
                order.Id,
                order.CookedAt,
                order.DeliveredAt,
                order.ClientId,
                order.RestaurantId
            }));

        modelBuilder.Entity<OrderItem>().HasData(
            orders.SelectMany(order => order.Items).Select(item => new
            {
                item.Id,
                item.OrderId,
                item.DishId,
                item.Quantity
            }));
    }
}
