using FoodDelivery.Application;
using FoodDelivery.Domain;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Npgsql;

namespace FoodDelivery.Infrastructure;

/// <summary>
/// Отображает сущности службы доставки на таблицы PostgreSQL.
/// </summary>
/// <param name="options">Параметры подключения и провайдера EF Core.</param>
public class FoodDeliveryDbContext(DbContextOptions<FoodDeliveryDbContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<DishCategory> Categories => Set<DishCategory>();
    public DbSet<Dish> Dishes => Set<Dish>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dish>().HasOne(dish => dish.Category).WithMany()
            .HasForeignKey(dish => dish.CategoryId).OnDelete(DeleteBehavior.ClientNoAction);
        modelBuilder.Entity<Dish>().HasOne(dish => dish.Restaurant).WithMany()
            .HasForeignKey(dish => dish.RestaurantId).OnDelete(DeleteBehavior.ClientNoAction);

        modelBuilder.Entity<Order>().HasOne(order => order.Client).WithMany()
            .HasForeignKey(order => order.ClientId).OnDelete(DeleteBehavior.ClientNoAction);
        modelBuilder.Entity<Order>().HasOne(order => order.Restaurant).WithMany()
            .HasForeignKey(order => order.RestaurantId).OnDelete(DeleteBehavior.ClientNoAction);

        modelBuilder.Entity<OrderItem>().HasOne(item => item.Order).WithMany(order => order.Items)
            .HasForeignKey(item => item.OrderId).OnDelete(DeleteBehavior.ClientNoAction);
        modelBuilder.Entity<OrderItem>().HasOne(item => item.Dish).WithMany()
            .HasForeignKey(item => item.DishId).OnDelete(DeleteBehavior.ClientNoAction);

        var seed = new DataSeeder();
        modelBuilder.Entity<Client>().HasData(seed.Clients);
        modelBuilder.Entity<Restaurant>().HasData(seed.Restaurants);
        modelBuilder.Entity<DishCategory>().HasData(seed.DishCategories);
        modelBuilder.Entity<Dish>().HasData(seed.Dishes.Select(dish => new
        {
            dish.Id,
            dish.Name,
            dish.Weight,
            dish.Price,
            dish.CategoryId,
            dish.RestaurantId
        }));
        modelBuilder.Entity<Order>().HasData(seed.Orders.Select(order => new
        {
            order.Id,
            order.ClientId,
            order.RestaurantId,
            order.CreatedAt,
            order.DeliveredAt,
            order.TotalAmount
        }));
        modelBuilder.Entity<OrderItem>().HasData(seed.OrderItems.Select(item => new
        {
            item.Id,
            item.OrderId,
            item.DishId,
            item.Quantity,
            item.UnitPrice
        }));
    }

    /// <inheritdoc />
    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            if (exception.Entries.Any(entry => entry.State == EntityState.Deleted))
            {
                throw new EntityConflictException("На сущность есть ссылки.");
            }

            throw new ArgumentException("Связанная сущность не найдена.", exception);
        }
    }

    internal async Task<bool> TrySaveChangesAsync(EntityEntry entry, CancellationToken cancellationToken)
    {
        try
        {
            await SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            entry.State = EntityState.Detached;
            return false;
        }
    }
}
