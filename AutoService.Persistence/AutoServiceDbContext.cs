using AutoService.Domain;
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

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(client =>
        {
            client.Property(entity => entity.FullName).HasMaxLength(150);
            client.Property(entity => entity.Phone).HasMaxLength(32);
            client.HasMany(entity => entity.Cars)
                .WithOne()
                .HasForeignKey(car => car.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Car>(car =>
        {
            car.Property(entity => entity.GovNumber).HasMaxLength(16);
            car.Property(entity => entity.Brand).HasMaxLength(80);
            car.Property(entity => entity.Model).HasMaxLength(80);
            car.HasIndex(entity => entity.GovNumber).IsUnique();
            car.HasAlternateKey(entity => new { entity.Id, entity.ClientId });
        });

        modelBuilder.Entity<Mechanic>(mechanic =>
        {
            mechanic.Property(entity => entity.PassportNumber).HasMaxLength(32);
            mechanic.Property(entity => entity.FullName).HasMaxLength(150);
            mechanic.HasIndex(entity => entity.PassportNumber).IsUnique();
            mechanic.ToTable(table => table.HasCheckConstraint("CK_Mechanics_Experience", "[Experience] >= 0"));
        });

        modelBuilder.Entity<WorkType>(workType =>
        {
            workType.Property(entity => entity.Name).HasMaxLength(150);
            workType.Property(entity => entity.Cost).HasPrecision(12, 2);
            workType.Property(entity => entity.Duration).HasPrecision(0);
            workType.ToTable(table => table.HasCheckConstraint("CK_WorkTypes_Cost", "[Cost] >= 0"));
        });

        modelBuilder.Entity<Order>(order =>
        {
            order.HasOne(entity => entity.Client)
                .WithMany()
                .HasForeignKey("ClientId")
                .OnDelete(DeleteBehavior.Restrict);
            order.HasOne(entity => entity.Car)
                .WithMany()
                .HasForeignKey("CarId", "ClientId")
                .HasPrincipalKey(car => new { car.Id, car.ClientId })
                .OnDelete(DeleteBehavior.Restrict);
            order.HasOne(entity => entity.Mechanic)
                .WithMany()
                .HasForeignKey("MechanicId")
                .OnDelete(DeleteBehavior.Restrict);
            order.HasIndex(entity => entity.ReceiptDate);
            order.ToTable(table => table.HasCheckConstraint(
                "CK_Orders_IssueDate", "[IssueDate] IS NULL OR [IssueDate] >= [ReceiptDate]"));

            order.HasMany(entity => entity.WorkTypes).WithMany()
                .UsingEntity<Dictionary<string, object>>(
                    "OrderWorkTypes",
                    link => link.HasOne<WorkType>().WithMany().HasForeignKey("WorkTypeId")
                        .OnDelete(DeleteBehavior.Restrict),
                    link => link.HasOne<Order>().WithMany().HasForeignKey("OrderId")
                        .OnDelete(DeleteBehavior.Cascade));
        });

        Seed(modelBuilder);
    }

    private static void Seed(ModelBuilder modelBuilder)
    {
        var sample = AutoServiceSampleData.Create();

        modelBuilder.Entity<Client>().HasData(sample.Clients.Select(client =>
            new { client.Id, client.FullName, client.Phone }));

        modelBuilder.Entity<Car>().HasData(sample.Cars.Select(car =>
            new { car.Id, car.ClientId, car.GovNumber, car.Brand, car.Model, car.Year }));

        modelBuilder.Entity<Mechanic>().HasData(sample.Mechanics.Select(mechanic =>
            new { mechanic.Id, mechanic.PassportNumber, mechanic.FullName, mechanic.Specialization, mechanic.Experience }));

        modelBuilder.Entity<WorkType>().HasData(sample.WorkTypes.Select(workType =>
            new { workType.Id, workType.Name, workType.Category, workType.Cost, workType.Duration }));

        modelBuilder.Entity<Order>().HasData(sample.Orders.Select(order => new
        {
            order.Id,
            CarId = order.Car.Id,
            ClientId = order.Client.Id,
            MechanicId = order.Mechanic.Id,
            order.ReceiptDate,
            order.IssueDate
        }));

        modelBuilder.SharedTypeEntity<Dictionary<string, object>>("OrderWorkTypes").HasData(
            sample.Orders.SelectMany(order => order.WorkTypes.Select(workType =>
                new { OrderId = order.Id, WorkTypeId = workType.Id })));
    }
}
