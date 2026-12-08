using FitnessGym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitnessGym.Infrastructure.EFCore.Configurations;

/// <summary>
/// Конфигурация базовой сущности человека
/// </summary>
public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable("persons");

        builder
            .HasKey(p => p.Id)
            .HasName("pk_persons");

        builder
            .Property(p => p.PassportNumber)
            .HasMaxLength(20);

        builder
            .Property(p => p.FullName)
            .HasMaxLength(200);

        builder
            .Property(p => p.Gender)
            .HasConversion<string>()
            .HasMaxLength(10);

        builder
            .HasIndex(p => p.PassportNumber)
            .IsUnique()
            .HasDatabaseName("ix_persons_passport_number");
    }
}
