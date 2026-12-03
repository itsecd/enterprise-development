using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EntityFrameworkCore.Context;

/// <summary>
/// Контекст базы данных службы доставки еды
/// </summary>
/// <param name="options">Параметры подключения к базе данных</param>
public class FoodDeliveryDbContext(
    DbContextOptions<FoodDeliveryDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Клиенты службы доставки
    /// </summary>
    public DbSet<Customer> Customers => Set<Customer>();

    /// <summary>
    /// Рестораны-партнеры
    /// </summary>
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();

    /// <summary>
    /// Категории блюд
    /// </summary>
    public DbSet<DishCategory> DishCategories => Set<DishCategory>();

    /// <summary>
    /// Блюда из меню ресторанов
    /// </summary>
    public DbSet<Dish> Dishes => Set<Dish>();

    /// <summary>
    /// Курьеры службы доставки
    /// </summary>
    public DbSet<Courier> Couriers => Set<Courier>();

    /// <summary>
    /// Заказы на доставку еды
    /// </summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>
    /// Настраивает свойства сущностей и связи между таблицами
    /// </summary>
    /// <param name="modelBuilder">Построитель модели базы данных</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(150);
            entity.Property(x => x.Phone).HasMaxLength(20);
            entity.Property(x => x.DeliveryAddress).HasMaxLength(250);
        });

        modelBuilder.Entity<Restaurant>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(150);
            entity.Property(x => x.Address).HasMaxLength(250);
            entity.Property(x => x.WorkingHours).HasMaxLength(50);
        });

        modelBuilder.Entity<DishCategory>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Dish>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(150);
            entity.Property(x => x.Price).HasPrecision(10, 2);

            entity.HasOne(x => x.Category)
                .WithMany(x => x.Dishes)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Restaurant)
                .WithMany()
                .HasForeignKey(x => x.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Courier>(entity =>
        {
            entity.Property(x => x.FullName).HasMaxLength(150);
            entity.Property(x => x.Phone).HasMaxLength(20);
            entity.Property(x => x.Vehicle).HasMaxLength(100);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(x => x.DeliveryAddress).HasMaxLength(250);
            entity.Property(x => x.TotalAmount).HasPrecision(10, 2);
            entity.Property(x => x.Comment).HasMaxLength(500);

            entity.HasOne(x => x.Customer)
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Restaurant)
                .WithMany()
                .HasForeignKey(x => x.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Courier)
                .WithMany()
                .HasForeignKey(x => x.CourierId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        DbSeed.Seed(modelBuilder);
    }
}