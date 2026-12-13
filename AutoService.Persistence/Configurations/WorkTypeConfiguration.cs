using AutoService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoService.Persistence.Configurations;

internal sealed class WorkTypeConfiguration : IEntityTypeConfiguration<WorkType>
{
    public void Configure(EntityTypeBuilder<WorkType> workType)
    {
        workType.Property(entity => entity.Name).HasMaxLength(150);
        workType.Property(entity => entity.Cost).HasPrecision(12, 2);
        workType.Property(entity => entity.Duration).HasPrecision(0);
        workType.ToTable(table => table.HasCheckConstraint("CK_WorkTypes_Cost", "[Cost] >= 0"));
    }
}
