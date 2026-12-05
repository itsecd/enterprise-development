using DryCleaning.Domain;
using DryCleaning.Domain.Seeds;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Postgres;

/// <summary>Таблицы и связи базы данных химчистки.</summary>
public sealed class DryCleaningDbContext(DbContextOptions<DryCleaningDbContext> options) : DbContext(options)
{
    /// <summary>Клиенты химчистки.</summary>
    public DbSet<Client> Clients => Set<Client>();

    /// <summary>Категории и тарифы.</summary>
    public DbSet<ItemCategory> Categories => Set<ItemCategory>();

    /// <summary>Изделия клиентов.</summary>
    public DbSet<Item> Items => Set<Item>();

    /// <summary>Заказы химчистки.</summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder model)
    {
        var clients = model.Entity<Client>();
        clients.Property(x => x.ClientId).HasIdentityOptions(startValue: 11);
        clients.Property(x => x.FullName).HasMaxLength(100);
        clients.Property(x => x.PhoneNumber).HasMaxLength(20);

        var categories = model.Entity<ItemCategory>();
        categories.HasKey(x => x.CategoryId);
        categories.Property(x => x.CategoryId).HasIdentityOptions(startValue: 11);
        categories.Property(x => x.CategoryName).HasMaxLength(50);
        categories.Property(x => x.Price).HasPrecision(10, 2);
        categories.HasIndex(x => x.CategoryName).IsUnique();

        var items = model.Entity<Item>();
        items.Property(x => x.ItemId).HasIdentityOptions(startValue: 11);
        items.Property(x => x.Name).HasMaxLength(100);
        items.Property(x => x.Material).HasMaxLength(100);
        items.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        var orders = model.Entity<Order>();
        orders.Property(x => x.Id).HasIdentityOptions(startValue: 13);
        orders.HasOne(x => x.Client).WithMany().HasForeignKey(x => x.ClientId)
            .OnDelete(DeleteBehavior.Restrict);
        orders.HasOne(x => x.Item).WithMany().HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        var seed = new TestData();
        clients.HasData(seed.Clients);
        categories.HasData(seed.Categories);
        items.HasData(seed.Items.Select(x => new
        {
            x.ItemId, x.Name, x.Material, x.Category.CategoryId
        }));
        orders.HasData(seed.Orders.Select(x => new
        {
            x.Id, x.Client.ClientId, x.Item.ItemId, x.Status, x.ProcessingDays,
            AcceptDate = DateTime.SpecifyKind(x.AcceptDate, DateTimeKind.Utc),
            CompletedDate = x.CompletedDate.HasValue
                ? DateTime.SpecifyKind(x.CompletedDate.Value, DateTimeKind.Utc)
                : (DateTime?)null
        }));
    }
}
