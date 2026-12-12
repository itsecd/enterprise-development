using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodDelivery.Infrastructure.EfCore.Configurations;

/// <summary>
/// Конфигурация EF Core для сущности <see cref="Dish"/>.
/// </summary>
public sealed class DishConfiguration : IEntityTypeConfiguration<Dish>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Dish> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(d => d.Description)
            .HasMaxLength(1000);

        builder.Property(d => d.Price)
            .HasPrecision(18, 2);

        builder.Property<int>("CategoryId");
        builder.HasOne(d => d.Category)
            .WithMany()
            .HasForeignKey("CategoryId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property<int>("RestaurantId");
        builder.HasOne(d => d.Restaurant)
            .WithMany()
            .HasForeignKey("RestaurantId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
