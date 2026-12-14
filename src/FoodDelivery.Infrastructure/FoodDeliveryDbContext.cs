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
        modelBuilder.Entity<ProcessedDelivery>(entity =>
        {
            entity.ToTable("processed_deliveries");
            entity.HasKey(message => message.Id).HasName("pk_processed_deliveries");
            entity.Property(message => message.Id).HasColumnName("id").ValueGeneratedNever();
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("clients");
            entity.Property(value => value.Id).HasColumnName("id");
            entity.Property(value => value.DeliveryAddress).HasColumnName("delivery_address");
            entity.Property(value => value.FullName).HasColumnName("full_name");
            entity.Property(value => value.PhoneNumber).HasColumnName("phone_number");
            entity.HasKey(value => value.Id).HasName("pk_clients");
        });

        modelBuilder.Entity<Dish>(entity =>
        {
            entity.ToTable("dishes");
            entity.Property(value => value.Id).HasColumnName("id");
            entity.Property(value => value.CategoryId).HasColumnName("category_id");
            entity.Property(value => value.Name).HasColumnName("name");
            entity.Property(value => value.Price).HasColumnName("price");
            entity.Property(value => value.RestaurantId).HasColumnName("restaurant_id");
            entity.Property(value => value.Weight).HasColumnName("weight");
            entity.HasKey(value => value.Id).HasName("pk_dishes");
            entity.HasIndex(value => value.CategoryId).HasDatabaseName("ix_dishes_category_id");
            entity.HasIndex(value => value.RestaurantId).HasDatabaseName("ix_dishes_restaurant_id");
        });

        modelBuilder.Entity<DishCategory>(entity =>
        {
            entity.ToTable("categories");
            entity.Property(value => value.Id).HasColumnName("id");
            entity.Property(value => value.Name).HasColumnName("name");
            entity.HasKey(value => value.Id).HasName("pk_categories");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("orders");
            entity.Property(value => value.Id).HasColumnName("id");
            entity.Property(value => value.ClientId).HasColumnName("client_id");
            entity.Property(value => value.CreatedAt).HasColumnName("created_at");
            entity.Property(value => value.DeliveredAt).HasColumnName("delivered_at");
            entity.Property(value => value.RestaurantId).HasColumnName("restaurant_id");
            entity.Property(value => value.TotalAmount).HasColumnName("total_amount");
            entity.HasKey(value => value.Id).HasName("pk_orders");
            entity.HasIndex(value => value.ClientId).HasDatabaseName("ix_orders_client_id");
            entity.HasIndex(value => value.RestaurantId).HasDatabaseName("ix_orders_restaurant_id");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("order_items");
            entity.Property(value => value.Id).HasColumnName("id");
            entity.Property(value => value.DishId).HasColumnName("dish_id");
            entity.Property(value => value.OrderId).HasColumnName("order_id");
            entity.Property(value => value.Quantity).HasColumnName("quantity");
            entity.Property(value => value.UnitPrice).HasColumnName("unit_price");
            entity.HasKey(value => value.Id).HasName("pk_order_items");
            entity.HasIndex(value => value.DishId).HasDatabaseName("ix_order_items_dish_id");
            entity.HasIndex(value => value.OrderId).HasDatabaseName("ix_order_items_order_id");
        });

        modelBuilder.Entity<Restaurant>(entity =>
        {
            entity.ToTable("restaurants");
            entity.Property(value => value.Id).HasColumnName("id");
            entity.Property(value => value.Address).HasColumnName("address");
            entity.Property(value => value.ClosingTime).HasColumnName("closing_time");
            entity.Property(value => value.Name).HasColumnName("name");
            entity.Property(value => value.OpeningTime).HasColumnName("opening_time");
            entity.Property(value => value.Rating).HasColumnName("rating");
            entity.HasKey(value => value.Id).HasName("pk_restaurants");
        });

        modelBuilder.Entity<Dish>().HasOne(dish => dish.Category).WithMany()
            .HasForeignKey(dish => dish.CategoryId).OnDelete(DeleteBehavior.ClientNoAction)
            .HasConstraintName("fk_dishes_categories_category_id");
        modelBuilder.Entity<Dish>().HasOne(dish => dish.Restaurant).WithMany()
            .HasForeignKey(dish => dish.RestaurantId).OnDelete(DeleteBehavior.ClientNoAction)
            .HasConstraintName("fk_dishes_restaurants_restaurant_id");

        modelBuilder.Entity<Order>().HasOne(order => order.Client).WithMany()
            .HasForeignKey(order => order.ClientId).OnDelete(DeleteBehavior.ClientNoAction)
            .HasConstraintName("fk_orders_clients_client_id");
        modelBuilder.Entity<Order>().HasOne(order => order.Restaurant).WithMany()
            .HasForeignKey(order => order.RestaurantId).OnDelete(DeleteBehavior.ClientNoAction)
            .HasConstraintName("fk_orders_restaurants_restaurant_id");

        modelBuilder.Entity<OrderItem>().HasOne(item => item.Order).WithMany(order => order.Items)
            .HasForeignKey(item => item.OrderId).OnDelete(DeleteBehavior.ClientNoAction)
            .HasConstraintName("fk_order_items_orders_order_id");
        modelBuilder.Entity<OrderItem>().HasOne(item => item.Dish).WithMany()
            .HasForeignKey(item => item.DishId).OnDelete(DeleteBehavior.ClientNoAction)
            .HasConstraintName("fk_order_items_dishes_dish_id");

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
