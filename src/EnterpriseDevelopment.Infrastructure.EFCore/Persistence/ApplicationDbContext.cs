using EnterpriseDevelopment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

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
    }

    /// <summary>
    /// Настраивает начальные данные для автоматической генерации миграций
    /// </summary>
    private static void ConfigureSeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DishCategory>().HasData(
            new { Id = 1, Name = "Пицца" },
            new { Id = 2, Name = "Суши" },
            new { Id = 3, Name = "Бургеры" },
            new { Id = 4, Name = "Супы" },
            new { Id = 5, Name = "Салаты" },
            new { Id = 6, Name = "Десерты" },
            new { Id = 7, Name = "Напитки" },
            new { Id = 8, Name = "Закуски" },
            new { Id = 9, Name = "Паста" },
            new { Id = 10, Name = "Горячие блюда" }
        );

        modelBuilder.Entity<Restaurant>().HasData(
            new { Id = 1, Name = "Сицилия", Address = "ул. Гагарина, 10", Rating = 4.7, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(23, 0) },
            new { Id = 2, Name = "Токио", Address = "ул. Московская, 25", Rating = 4.6, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(23, 30) },
            new { Id = 3, Name = "Burger House", Address = "ул. Победы, 15", Rating = 4.4, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(22, 0) },
            new { Id = 4, Name = "Хачапури", Address = "ул. Ленинградская, 40", Rating = 4.8, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(23, 0) },
            new { Id = 5, Name = "Вилка", Address = "ул. Советской Армии, 30", Rating = 4.3, OpeningTime = new TimeOnly(8, 0), ClosingTime = new TimeOnly(21, 0) },
            new { Id = 6, Name = "Паста Бар", Address = "ул. Самарская, 81", Rating = 4.5, OpeningTime = new TimeOnly(11, 0), ClosingTime = new TimeOnly(23, 0) },
            new { Id = 7, Name = "Шашлык №1", Address = "ул. Победы, 90", Rating = 4.2, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(22, 0) },
            new { Id = 8, Name = "Green Food", Address = "ул. Осипенко, 12", Rating = 4.6, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(21, 0) },
            new { Id = 9, Name = "Sweet Home", Address = "ул. Полевая, 55", Rating = 4.9, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(22, 0) },
            new { Id = 10, Name = "Горячий двор", Address = "ул. Авроры, 100", Rating = 4.1, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(23, 0) }
        );

        modelBuilder.Entity<Client>().HasData(
            new { Id = 1, FullName = "Иванов Иван Иванович", PhoneNumber = "+79991234501", DeliveryAddress = "ул. Гагарина, 10" },
            new { Id = 2, FullName = "Петров Пётр Сергеевич", PhoneNumber = "+79991234502", DeliveryAddress = "ул. Московская, 25" },
            new { Id = 3, FullName = "Сидорова Анна Андреевна", PhoneNumber = "+79991234503", DeliveryAddress = "ул. Победы, 15" },
            new { Id = 4, FullName = "Кузнецов Алексей Олегович", PhoneNumber = "+79991234504", DeliveryAddress = "ул. Ленинградская, 40" },
            new { Id = 5, FullName = "Смирнова Екатерина Павловна", PhoneNumber = "+79991234505", DeliveryAddress = "ул. Советской Армии, 30" },
            new { Id = 6, FullName = "Попов Дмитрий Игоревич", PhoneNumber = "+79991234506", DeliveryAddress = "ул. Самарская, 81" },
            new { Id = 7, FullName = "Соколова Мария Олеговна", PhoneNumber = "+79991234507", DeliveryAddress = "ул. Осипенко, 12" },
            new { Id = 8, FullName = "Морозов Артём Сергеевич", PhoneNumber = "+79991234508", DeliveryAddress = "ул. Полевая, 55" },
            new { Id = 9, FullName = "Волкова Алина Романовна", PhoneNumber = "+79991234509", DeliveryAddress = "ул. Авроры, 100" },
            new { Id = 10, FullName = "Орлов Максим Евгеньевич", PhoneNumber = "+79991234510", DeliveryAddress = "Московское шоссе, 20" }
        );

        modelBuilder.Entity<Dish>().HasData(
            new { Id = 1, Name = "Пепперони", Weight = 450, Price = 520m, CategoryId = 1, RestaurantId = 1 },
            new { Id = 2, Name = "Маргарита", Weight = 420, Price = 450m, CategoryId = 1, RestaurantId = 1 },
            new { Id = 3, Name = "Филадельфия", Weight = 260, Price = 650m, CategoryId = 2, RestaurantId = 2 },
            new { Id = 4, Name = "Калифорния", Weight = 240, Price = 590m, CategoryId = 2, RestaurantId = 2 },
            new { Id = 5, Name = "Чизбургер", Weight = 320, Price = 390m, CategoryId = 3, RestaurantId = 3 },
            new { Id = 6, Name = "Хачапури по-аджарски", Weight = 400, Price = 480m, CategoryId = 10, RestaurantId = 4 },
            new { Id = 7, Name = "Борщ", Weight = 350, Price = 300m, CategoryId = 4, RestaurantId = 5 },
            new { Id = 8, Name = "Карбонара", Weight = 330, Price = 510m, CategoryId = 9, RestaurantId = 6 },
            new { Id = 9, Name = "Шашлык из свинины", Weight = 300, Price = 560m, CategoryId = 10, RestaurantId = 7 },
            new { Id = 10, Name = "Цезарь", Weight = 250, Price = 420m, CategoryId = 5, RestaurantId = 8 },
            new { Id = 11, Name = "Чизкейк", Weight = 180, Price = 350m, CategoryId = 6, RestaurantId = 9 },
            new { Id = 12, Name = "Лимонад", Weight = 500, Price = 230m, CategoryId = 7, RestaurantId = 10 }
        );

        modelBuilder.Entity<Order>().HasData(
            new { Id = 1, ClientId = 1, RestaurantId = 1, CreatedAt = Utc(1, 12, 0), DeliveredAt = (DateTimeOffset?)Utc(1, 12, 30) },
            new { Id = 2, ClientId = 2, RestaurantId = 1, CreatedAt = Utc(2, 13, 0), DeliveredAt = (DateTimeOffset?)Utc(2, 13, 25) },
            new { Id = 3, ClientId = 3, RestaurantId = 1, CreatedAt = Utc(3, 18, 0), DeliveredAt = (DateTimeOffset?)Utc(3, 18, 20) },
            new { Id = 4, ClientId = 1, RestaurantId = 1, CreatedAt = Utc(4, 19, 0), DeliveredAt = (DateTimeOffset?)Utc(4, 19, 20) },
            new { Id = 5, ClientId = 4, RestaurantId = 2, CreatedAt = Utc(5, 12, 0), DeliveredAt = (DateTimeOffset?)Utc(5, 12, 40) },
            new { Id = 6, ClientId = 5, RestaurantId = 2, CreatedAt = Utc(6, 14, 0), DeliveredAt = (DateTimeOffset?)Utc(6, 14, 35) },
            new { Id = 7, ClientId = 1, RestaurantId = 2, CreatedAt = Utc(7, 18, 0), DeliveredAt = (DateTimeOffset?)Utc(7, 18, 45) },
            new { Id = 8, ClientId = 6, RestaurantId = 3, CreatedAt = Utc(8, 16, 0), DeliveredAt = (DateTimeOffset?)Utc(8, 16, 15) },
            new { Id = 9, ClientId = 7, RestaurantId = 3, CreatedAt = Utc(9, 16, 0), DeliveredAt = (DateTimeOffset?)Utc(9, 16, 30) },
            new { Id = 10, ClientId = 1, RestaurantId = 3, CreatedAt = Utc(10, 16, 0), DeliveredAt = (DateTimeOffset?)Utc(10, 16, 15) },
            new { Id = 11, ClientId = 8, RestaurantId = 4, CreatedAt = Utc(11, 12, 0), DeliveredAt = (DateTimeOffset?)Utc(11, 12, 25) },
            new { Id = 12, ClientId = 9, RestaurantId = 5, CreatedAt = Utc(12, 13, 0), DeliveredAt = (DateTimeOffset?)Utc(12, 13, 40) }
        );

        modelBuilder.Entity<OrderItem>().HasData(
            new { OrderId = 1, DishId = 1, Quantity = 1 },
            new { OrderId = 1, DishId = 2, Quantity = 1 },
            new { OrderId = 2, DishId = 2, Quantity = 2 },
            new { OrderId = 3, DishId = 1, Quantity = 2 },
            new { OrderId = 3, DishId = 2, Quantity = 1 },
            new { OrderId = 4, DishId = 1, Quantity = 1 },
            new { OrderId = 4, DishId = 2, Quantity = 2 },
            new { OrderId = 5, DishId = 3, Quantity = 1 },
            new { OrderId = 5, DishId = 4, Quantity = 1 },
            new { OrderId = 6, DishId = 3, Quantity = 2 },
            new { OrderId = 7, DishId = 3, Quantity = 1 },
            new { OrderId = 7, DishId = 4, Quantity = 2 },
            new { OrderId = 8, DishId = 5, Quantity = 2 },
            new { OrderId = 9, DishId = 5, Quantity = 1 },
            new { OrderId = 10, DishId = 5, Quantity = 3 },
            new { OrderId = 11, DishId = 6, Quantity = 2 },
            new { OrderId = 12, DishId = 7, Quantity = 2 }
        );
    }

    /// <summary>
    /// Создаёт дату заказа в UTC
    /// </summary>
    private static DateTimeOffset Utc(int day, int hour, int minute)
    {
        return new DateTimeOffset(
            2026, 9, day, hour, minute, 0, TimeSpan.Zero);
    }
}
