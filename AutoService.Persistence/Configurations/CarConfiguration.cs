using AutoService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoService.Persistence.Configurations;

internal sealed class CarConfiguration : IEntityTypeConfiguration<Car>
{
    public void Configure(EntityTypeBuilder<Car> car)
    {
        car.Property(entity => entity.GovNumber).HasMaxLength(16);
        car.Property(entity => entity.Brand).HasMaxLength(80);
        car.Property(entity => entity.Model).HasMaxLength(80);
        car.HasIndex(entity => entity.GovNumber).IsUnique();
        car.HasAlternateKey(entity => new { entity.Id, entity.ClientId });
    }
}
