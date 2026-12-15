using AutoService.Domain;
using AutoService.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Persistence;

/// <summary>Хранилище автосервиса на SQL Server.</summary>
/// <param name="options">Параметры EF Core и строка подключения.</param>
public sealed class AutoServiceDbContext(DbContextOptions<AutoServiceDbContext> options) : DbContext(options)
{
    /// <summary>Клиенты автосервиса.</summary>
    public DbSet<Client> Clients => Set<Client>();

    /// <summary>Автомобили клиентов.</summary>
    public DbSet<Car> Cars => Set<Car>();

    /// <summary>Механики автосервиса.</summary>
    public DbSet<Mechanic> Mechanics => Set<Mechanic>();

    /// <summary>Каталог видов работ.</summary>
    public DbSet<WorkType> WorkTypes => Set<WorkType>();

    /// <summary>Заказы на обслуживание.</summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>Идентификаторы заказов, принятых из RabbitMQ.</summary>
    public DbSet<OrderImportReceipt> OrderImportReceipts => Set<OrderImportReceipt>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ClientConfiguration());
        modelBuilder.ApplyConfiguration(new CarConfiguration());
        modelBuilder.ApplyConfiguration(new MechanicConfiguration());
        modelBuilder.ApplyConfiguration(new WorkTypeConfiguration());
        modelBuilder.ApplyConfiguration(new OrderConfiguration());
        modelBuilder.ApplyConfiguration(new OrderImportReceiptConfiguration());

        AutoServiceSeedConfiguration.Apply(modelBuilder);
    }
}
