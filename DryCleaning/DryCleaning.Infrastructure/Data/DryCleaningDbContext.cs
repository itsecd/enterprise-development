using Microsoft.EntityFrameworkCore;
using DryCleaning.Domain.Models;
using DryCleaning.Domain.Data;

namespace DryCleaning.Infrastructure.Data;

/// <summary>
/// Контекст базы данных
/// </summary>
/// <param name="options">Параметры конфигурации контекста базы данных</param>
public class DryCleaningDbContext(DbContextOptions<DryCleaningDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Таблица категорий изделий
    /// </summary>
    public DbSet<Category> Categories { get; set; }

    /// <summary>
    /// Таблица клиентов
    /// </summary>
    public DbSet<Client> Clients { get; set; }

    /// <summary>
    /// Таблица изделий
    /// </summary>
    public DbSet<Item> Items { get; set; }

    /// <summary>
    /// Таблица заказов
    /// </summary>
    public DbSet<Order> Orders { get; set; }

    /// <summary>
    /// Настройка связей между сущностями и заполнение начальными данными
    /// </summary>
    /// <param name="modelBuilder">Построитель модели базы данных</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Client)
            .WithMany()
            .HasForeignKey(o => o.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Item)
            .WithMany()
            .HasForeignKey(o => o.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Item>()
            .HasOne(i => i.Category)
            .WithMany()
            .HasForeignKey(i => i.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Category>().HasData(DataSeed.GetCategories());
        modelBuilder.Entity<Client>().HasData(DataSeed.GetClients());
        modelBuilder.Entity<Item>().HasData(DataSeed.GetItems().Select(i => new { i.Id, i.Name, i.Material, i.CategoryId }));

        var orders = DataSeed.GetOrders().Select(o => new
        {
            o.Id,
            o.ClientId,
            o.ItemId,
            o.AcceptDate,
            o.ExeDays,
            o.Status
        });
        modelBuilder.Entity<Order>().HasData(orders);
    }
}
