using FitnessGym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitnessGym.Infrastructure.EFCore.Configurations;

/// <summary>
/// Конфигурация сущности записи на занятие
/// </summary>
public class TrainingSessionConfiguration : IEntityTypeConfiguration<TrainingSession>
{
    public void Configure(EntityTypeBuilder<TrainingSession> builder)
    {
        builder.ToTable("TrainingSessions");

        builder
            .HasOne(s => s.Client)
            .WithMany()
            .HasForeignKey("ClientId");

        builder
            .HasOne(s => s.Trainer)
            .WithMany()
            .HasForeignKey("TrainerId");
    }
}
