using AutoService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoService.Persistence.Configurations;

internal sealed class MechanicConfiguration : IEntityTypeConfiguration<Mechanic>
{
    public void Configure(EntityTypeBuilder<Mechanic> mechanic)
    {
        mechanic.Property(entity => entity.PassportNumber).HasMaxLength(32);
        mechanic.Property(entity => entity.FullName).HasMaxLength(150);
        mechanic.HasIndex(entity => entity.PassportNumber).IsUnique();
        mechanic.ToTable(table => table.HasCheckConstraint("CK_Mechanics_Experience", "[Experience] >= 0"));
    }
}
