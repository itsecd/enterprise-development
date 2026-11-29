using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodDelivery.Infrastructure.EfCore.Configurations;

/// <summary>
/// Конфигурация EF Core для сущности <see cref="OrderItem"/>.
/// </summary>
public sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property<int>("OrderId");
        builder.Property<int>("DishId");

        builder.HasOne(i => i.Dish)
            .WithMany()
            .HasForeignKey("DishId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(i => i.SubTotal);
    }
}
