using AutoService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoService.Persistence.Configurations;

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> order)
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
    }
}
