using FitnessGym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitnessGym.Infrastructure.EFCore.Configurations;

/// <summary>
/// Конфигурация сущности тренера
/// </summary>
public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
{
    public void Configure(EntityTypeBuilder<Trainer> builder)
    {
        builder.ToTable("trainers");

        builder
            .HasOne(t => t.Specialization)
            .WithMany()
            .HasForeignKey("SpecializationId")
            .HasConstraintName("fk_trainers_specializations_specialization_id")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
