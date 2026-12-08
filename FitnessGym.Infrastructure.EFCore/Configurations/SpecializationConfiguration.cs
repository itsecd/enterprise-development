using FitnessGym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitnessGym.Infrastructure.EFCore.Configurations;

/// <summary>
/// Конфигурация справочника специализаций тренеров
/// </summary>
public class SpecializationConfiguration : IEntityTypeConfiguration<Specialization>
{
    public void Configure(EntityTypeBuilder<Specialization> builder)
    {
        builder.ToTable("specializations");

        builder
            .HasKey(s => s.Id)
            .HasName("pk_specializations");

        builder
            .Property(s => s.Name)
            .HasMaxLength(100);

        builder
            .HasIndex(s => s.Name)
            .IsUnique()
            .HasDatabaseName("ix_specializations_name");
    }
}
