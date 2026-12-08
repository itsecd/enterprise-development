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
        builder.ToTable("training_sessions");

        builder
            .HasKey(s => s.Id)
            .HasName("pk_training_sessions");

        builder
            .Property(s => s.HallName)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder
            .HasOne(s => s.Client)
            .WithMany()
            .HasForeignKey("ClientId")
            .HasConstraintName("fk_training_sessions_clients_client_id");

        builder
            .HasOne(s => s.Trainer)
            .WithMany()
            .HasForeignKey("TrainerId")
            .HasConstraintName("fk_training_sessions_trainers_trainer_id");
    }
}
