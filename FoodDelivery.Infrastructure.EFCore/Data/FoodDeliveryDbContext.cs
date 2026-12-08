using FoodDelivery.Domain.Data;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EFCore.Data;

/// <summary>
/// Контекст базы данных PostgreSQL для службы доставки еды.
/// </summary>
public class FoodDeliveryDbContext(DbContextOptions<FoodDeliveryDbContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<DishCategory> Categories => Set<DishCategory>();
    public DbSet<Dish> Dishes => Set<Dish>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var seedData = DataSeeder.Seed();

        var orderDishes = seedData.Orders
            .SelectMany(o => o.Dishes.Select(d => new { order_id = o.Id, dish_id = d.Id }))
            .ToArray();

        foreach (var dish in seedData.Dishes)
        {
            dish.Category = null;
            dish.Restaurant = null;
        }

        foreach (var order in seedData.Orders)
        {
            order.Client = null;
            order.Restaurant = null;
            order.Dishes = [];
        }

        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("clients");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Phone).IsRequired().HasMaxLength(30);
            entity.Property(e => e.DeliveryAddress).IsRequired().HasMaxLength(300);

            entity.HasData(seedData.Clients);
        });

        modelBuilder.Entity<Restaurant>(entity =>
        {
            entity.ToTable("restaurants");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(300);

            entity.HasData(seedData.Restaurants);
        });

        modelBuilder.Entity<DishCategory>(entity =>
        {
            entity.ToTable("dish_categories");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);

            entity.HasData(seedData.Categories);
        });

        modelBuilder.Entity<Dish>(entity =>
        {
            entity.ToTable("dishes");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Price).HasPrecision(10, 2);

            entity.HasOne(d => d.Category)
                .WithMany()
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Restaurant)
                .WithMany()
                .HasForeignKey(d => d.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasData(seedData.Dishes);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("orders");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TotalPrice).HasPrecision(10, 2);

            entity.HasOne(o => o.Client)
                .WithMany()
                .HasForeignKey(o => o.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(o => o.Restaurant)
                .WithMany()
                .HasForeignKey(o => o.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasData(seedData.Orders);

            entity.HasMany(o => o.Dishes)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>(
                    "order_dishes",
                    j => j.HasOne<Dish>().WithMany().HasForeignKey("dish_id").OnDelete(DeleteBehavior.Cascade),
                    j => j.HasOne<Order>().WithMany().HasForeignKey("order_id").OnDelete(DeleteBehavior.Cascade),
                    j =>
                    {
                        j.ToTable("order_dishes");
                        j.HasKey("order_id", "dish_id");
                        j.HasData(orderDishes);
                    });
        });
    }
}