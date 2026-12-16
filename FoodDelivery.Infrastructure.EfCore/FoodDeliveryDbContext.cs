using FoodDelivery.Domain.Data;
using FoodDelivery.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore;

/// <summary>
/// Контекст базы данных службы доставки еды
/// </summary>
public class FoodDeliveryDbContext(DbContextOptions<FoodDeliveryDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Категории блюд
    /// </summary>
    public DbSet<DishCategory> Categories => Set<DishCategory>();

    /// <summary>
    /// Рестораны
    /// </summary>
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();

    /// <summary>
    /// Блюда
    /// </summary>
    public DbSet<Dish> Dishes => Set<Dish>();

    /// <summary>
    /// Клиенты
    /// </summary>
    public DbSet<Customer> Customers => Set<Customer>();

    /// <summary>
    /// Курьеры
    /// </summary>
    public DbSet<Courier> Couriers => Set<Courier>();

    /// <summary>
    /// Заказы
    /// </summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>
    /// Позиции заказов
    /// </summary>
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    /// <summary>
    /// Настройка модели базы данных и начальных данных
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<DishCategory>(entity =>
        {
            entity.ToTable("dish_categories");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.Name)
                .HasColumnName("name")
                .HasMaxLength(100)
                .IsRequired();

            entity.HasData(FoodDeliveryData.Categories.Select(c => new
            {
                c.Id,
                c.Name
            }));
        });

        modelBuilder.Entity<Restaurant>(entity =>
        {
            entity.ToTable("restaurants");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.Name)
                .HasColumnName("name")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.Address)
                .HasColumnName("address")
                .HasMaxLength(250)
                .IsRequired();

            entity.Property(x => x.Rating)
                .HasColumnName("rating");

            entity.Property(x => x.WorkingHours)
                .HasColumnName("working_hours")
                .HasMaxLength(50)
                .IsRequired();

            entity.HasData(FoodDeliveryData.Restaurants.Select(r => new
            {
                r.Id,
                r.Name,
                r.Address,
                r.Rating,
                r.WorkingHours
            }));
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("customers");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.FullName)
                .HasColumnName("full_name")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.PhoneNumber)
                .HasColumnName("phone_number")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.Address)
                .HasColumnName("address")
                .HasMaxLength(250)
                .IsRequired();

            entity.HasData(FoodDeliveryData.Customers.Select(c => new
            {
                c.Id,
                c.FullName,
                c.PhoneNumber,
                c.Address
            }));
        });

        modelBuilder.Entity<Courier>(entity =>
        {
            entity.ToTable("couriers");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.FullName)
                .HasColumnName("full_name")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.PhoneNumber)
                .HasColumnName("phone_number")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.Transport)
                .HasColumnName("transport")
                .IsRequired();

            entity.HasData(FoodDeliveryData.Couriers.Select(c => new
            {
                c.Id,
                c.FullName,
                c.PhoneNumber,
                c.Transport
            }));
        });

        modelBuilder.Entity<Dish>(entity =>
        {
            entity.ToTable("dishes");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.Name)
                .HasColumnName("name")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.Weight)
                .HasColumnName("weight")
                .IsRequired();

            entity.Property(x => x.Price)
                .HasColumnName("price")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.CategoryId)
                .HasColumnName("category_id")
                .IsRequired();

            entity.Property(x => x.RestaurantId)
                .HasColumnName("restaurant_id")
                .IsRequired();

            entity.HasOne(x => x.Category)
                .WithMany(c => c.Dishes)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Restaurant)
                .WithMany(r => r.Dishes)
                .HasForeignKey(x => x.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasData(FoodDeliveryData.Dishes.Select(d => new
            {
                d.Id,
                d.Name,
                d.Weight,
                d.Price,
                d.CategoryId,
                d.RestaurantId
            }));
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("orders");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.Property(x => x.DeliveredAt)
                .HasColumnName("delivered_at")
                .IsRequired(false);

            entity.Ignore(x => x.DeliveryDuration);

            entity.Property(x => x.DeliveryAddress)
                .HasColumnName("delivery_address")
                .HasMaxLength(250)
                .IsRequired();

            entity.Property(x => x.Status)
                .HasColumnName("status")
                .IsRequired();

            entity.Property(x => x.CustomerId)
                .HasColumnName("customer_id")
                .IsRequired();

            entity.Property(x => x.RestaurantId)
                .HasColumnName("restaurant_id")
                .IsRequired();

            entity.Property(x => x.CourierId)
                .HasColumnName("courier_id")
                .IsRequired(false);

            entity.Property(x => x.PaymentMethod)
                .HasColumnName("payment_method")
                .IsRequired();

            entity.Property(x => x.DeliveryFee)
                .HasColumnName("delivery_fee")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.Total)
                .HasColumnName("total")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.HasOne(x => x.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Restaurant)
                .WithMany(r => r.Orders)
                .HasForeignKey(x => x.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Courier)
                .WithMany(c => c.Orders)
                .HasForeignKey(x => x.CourierId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasData(FoodDeliveryData.Orders.Select(o => new
            {
                o.Id,
                o.CreatedAt,
                o.DeliveredAt,
                o.DeliveryAddress,
                o.Status,
                o.CustomerId,
                o.RestaurantId,
                o.CourierId,
                o.PaymentMethod,
                o.DeliveryFee,
                o.Total
            }));
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("order_items");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.Quantity)
                .HasColumnName("quantity")
                .IsRequired();

            entity.Property(x => x.UnitPrice)
                .HasColumnName("unit_price")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.OrderId)
                .HasColumnName("order_id")
                .IsRequired();

            entity.Property(x => x.DishId)
                .HasColumnName("dish_id")
                .IsRequired();

            entity.HasOne(x => x.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Dish)
                .WithMany(d => d.OrderItems)
                .HasForeignKey(x => x.DishId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasData(FoodDeliveryData.OrderItems.Select(i => new
            {
                i.Id,
                i.Quantity,
                i.UnitPrice,
                i.OrderId,
                i.DishId
            }));
        });
    }
}
