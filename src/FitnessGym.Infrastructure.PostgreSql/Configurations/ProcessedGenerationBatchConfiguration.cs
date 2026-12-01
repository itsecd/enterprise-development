using FitnessGym.Infrastructure.PostgreSql.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitnessGym.Infrastructure.PostgreSql.Configurations;

public sealed class ProcessedGenerationBatchConfiguration : IEntityTypeConfiguration<ProcessedGenerationBatch>
{
    public void Configure(EntityTypeBuilder<ProcessedGenerationBatch> builder)
    {
        builder.ToTable("ProcessedGenerationBatches");
        builder.HasKey(batch => batch.Id);
        builder.Property(batch => batch.Id).ValueGeneratedNever();
        builder.Property(batch => batch.ProcessedAt).HasColumnType("timestamp with time zone");
    }
}
