using EnterpriseDevelopment.Domain;
using EnterpriseDevelopment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql.NameTranslation;

namespace EnterpriseDevelopment.Infrastructure.EFCore.Persistence;

/// <summary>
/// Контекст базы данных службы доставки еды
/// </summary>
public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Dish> Dishes => Set<Dish>();
    public DbSet<DishCategory> DishCategories => Set<DishCategory>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Client>()
            .HasKey(client => client.Id);

        modelBuilder.Entity<DishCategory>()
            .HasKey(category => category.Id);

        modelBuilder.Entity<Restaurant>()
            .HasKey(restaurant => restaurant.Id);

        modelBuilder.Entity<Dish>(entity =>
        {
            entity.HasKey(dish => dish.Id);

            entity.Property(dish => dish.Price)
                .HasPrecision(18, 2);

            entity.HasOne(dish => dish.Category)
                .WithMany()
                .HasForeignKey(dish => dish.CategoryId);

            entity.HasOne(dish => dish.Restaurant)
                .WithMany()
                .HasForeignKey(dish => dish.RestaurantId);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(order => order.Id);

            entity.Ignore(order => order.TotalAmount);
            entity.Ignore(order => order.DeliveryTime);
            entity.Ignore(order => order.Dishes);

            entity.HasOne(order => order.Client)
                .WithMany()
                .HasForeignKey(order => order.ClientId);

            entity.HasOne(order => order.Restaurant)
                .WithMany()
                .HasForeignKey(order => order.RestaurantId);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(item => new
            {
                item.OrderId,
                item.DishId
            });

            entity.Property(item => item.Quantity)
                .IsRequired();

            entity.HasOne(item => item.Order)
                .WithMany()
                .HasForeignKey(item => item.OrderId);

            entity.HasOne(item => item.Dish)
                .WithMany()
                .HasForeignKey(item => item.DishId);
        });

        // Последовательности не должны пересекаться с ID начальных данных
        modelBuilder.Entity<Client>()
            .Property(client => client.Id)
            .HasIdentityOptions(startValue: 100);

        modelBuilder.Entity<DishCategory>()
            .Property(category => category.Id)
            .HasIdentityOptions(startValue: 100);

        modelBuilder.Entity<Restaurant>()
            .Property(restaurant => restaurant.Id)
            .HasIdentityOptions(startValue: 100);

        modelBuilder.Entity<Dish>()
            .Property(dish => dish.Id)
            .HasIdentityOptions(startValue: 100);

        modelBuilder.Entity<Order>()
            .Property(order => order.Id)
            .HasIdentityOptions(startValue: 100);

        ConfigureSeedData(modelBuilder);

        // Меняем только прикладную модель, сохраняя формат истории миграций EF Core.
        var translator = new NpgsqlSnakeCaseNameTranslator();
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            entity.SetTableName(translator.TranslateTypeName(entity.GetTableName()!));
            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(translator.TranslateMemberName(property.Name));
            }
        }
    }

    /// <summary>
    /// Настраивает начальные данные для автоматической генерации миграций
    /// </summary>
    private static void ConfigureSeedData(ModelBuilder modelBuilder)
    {
        var dataSeeder = new DataSeeder();

        modelBuilder.Entity<DishCategory>().HasData(dataSeeder.Categories);
        modelBuilder.Entity<Restaurant>().HasData(dataSeeder.Restaurants);
        modelBuilder.Entity<Client>().HasData(dataSeeder.Clients);

        modelBuilder.Entity<Dish>().HasData(dataSeeder.Dishes.Select(dish => new
        {
            dish.Id,
            dish.Name,
            dish.Weight,
            dish.Price,
            dish.CategoryId,
            dish.RestaurantId
        }));

        modelBuilder.Entity<Order>().HasData(dataSeeder.Orders.Select(order => new
        {
            order.Id,
            order.ClientId,
            order.RestaurantId,
            order.CreatedAt,
            order.DeliveredAt
        }));

        modelBuilder.Entity<OrderItem>().HasData(dataSeeder.Orders.SelectMany(order => order.Dishes
            .GroupBy(dish => dish.Id)
            .Select(group => new
            {
                OrderId = order.Id,
                DishId = group.Key,
                Quantity = group.Count()
            })));
    }
}
