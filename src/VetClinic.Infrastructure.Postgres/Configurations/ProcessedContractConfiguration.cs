using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetClinic.Domain.Entities;

namespace VetClinic.Infrastructure.Postgres.Configurations;

internal sealed class ProcessedContractConfiguration : IEntityTypeConfiguration<ProcessedContract>
{
    public void Configure(EntityTypeBuilder<ProcessedContract> builder)
    {
        builder.ToTable("processed_contracts");

        builder.HasKey(contract => contract.ExternalId).HasName("pk_processed_contracts");
        builder.Property(contract => contract.ExternalId).HasColumnName("external_id");
        builder.Property(contract => contract.ProcessedAt).HasColumnName("processed_at").HasColumnType("timestamp");
    }
}
