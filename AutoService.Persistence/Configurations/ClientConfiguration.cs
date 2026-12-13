using AutoService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoService.Persistence.Configurations;

internal sealed class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> client)
    {
        client.Property(entity => entity.FullName).HasMaxLength(150);
        client.Property(entity => entity.Phone).HasMaxLength(32);
        client.HasMany(entity => entity.Cars)
            .WithOne()
            .HasForeignKey(car => car.ClientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
