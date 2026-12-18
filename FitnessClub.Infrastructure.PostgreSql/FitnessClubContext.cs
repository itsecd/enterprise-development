using FitnessClub.Domain.Data;
using FitnessClub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Infrastructure.PostgreSql;

/// <summary>
/// Контекст базы данных фитнес-клуба.
/// </summary>
/// <param name="options">Настройки подключения и модели EF Core.</param>
public class FitnessClubContext(DbContextOptions<FitnessClubContext> options) : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigurePerson<Client>(modelBuilder);
        ConfigurePerson<Trainer>(modelBuilder);

        modelBuilder.Entity<ProcessedMessage>().ToTable("processed_messages");

        var clients = modelBuilder.Entity<Client>();
        clients.ToTable("clients", table => table.HasCheckConstraint(
            "ck_clients_passport_number", "length(passport_number) > 0 AND passport_number = btrim(passport_number)"));
        clients.Property(client => client.PhoneNumber).HasMaxLength(32);
        clients.HasIndex(client => client.SubscriptionEndDate);

        var trainers = modelBuilder.Entity<Trainer>();
        trainers.ToTable("trainers", table => table.HasCheckConstraint(
            "ck_trainers_passport_number", "length(passport_number) > 0 AND passport_number = btrim(passport_number)"));
        trainers.HasOne(trainer => trainer.Specialization).WithMany()
            .HasForeignKey("SpecializationId").IsRequired().OnDelete(DeleteBehavior.Restrict);

        var gyms = modelBuilder.Entity<Gym>();
        gyms.ToTable("gyms");
        gyms.Property(gym => gym.Name).HasMaxLength(100);
        gyms.HasIndex(gym => gym.Name).IsUnique();

        var specializations = modelBuilder.Entity<Specialization>();
        specializations.ToTable("specializations");
        specializations.Property(item => item.Name).HasMaxLength(100);
        specializations.HasIndex(item => item.Name).IsUnique();

        var sessions = modelBuilder.Entity<TrainingSession>();
        sessions.ToTable("training_sessions");
        sessions.Property(session => session.StartsAt).HasColumnType("timestamp without time zone");
        sessions.Property(session => session.EndsAt).HasColumnType("timestamp without time zone");
        sessions.HasOne(session => session.Client).WithMany()
            .HasForeignKey("ClientId").IsRequired().OnDelete(DeleteBehavior.Restrict);
        sessions.HasOne(session => session.Trainer).WithMany(trainer => trainer.TrainingSessions)
            .HasForeignKey("TrainerId").IsRequired().OnDelete(DeleteBehavior.Restrict);
        sessions.HasOne(session => session.Gym).WithMany()
            .HasForeignKey("GymId").IsRequired().OnDelete(DeleteBehavior.Restrict);
        sessions.HasIndex("GymId", nameof(TrainingSession.StartsAt));

        var seed = new FitnessClubDataSeeder(new DateTime(2026, 9, 25, 12, 0, 0));
        gyms.HasData(seed.Gyms);
        specializations.HasData(seed.Specializations);
        clients.HasData(seed.Clients);
        trainers.HasData(seed.Trainers.Select(trainer => new
        {
            trainer.Id,
            trainer.PassportNumber,
            trainer.FullName,
            trainer.Gender,
            trainer.BirthDate,
            trainer.WorkExperience,
            SpecializationId = trainer.Specialization.Id
        }));
        sessions.HasData(seed.TrainingSessions.Select(session => new
        {
            session.Id,
            ClientId = session.Client.Id,
            TrainerId = session.Trainer.Id,
            GymId = session.Gym.Id,
            session.StartsAt,
            session.EndsAt,
            session.IsTrial
        }));
    }

    /// <summary>
    /// Настроить общие поля клиента и тренера.
    /// </summary>
    /// <typeparam name="T">Тип сущности, унаследованной от Person.</typeparam>
    /// <param name="modelBuilder">Билдер модели EF Core.</param>
    private static void ConfigurePerson<T>(ModelBuilder modelBuilder) where T : Person
    {
        var person = modelBuilder.Entity<T>();
        person.Property(item => item.PassportNumber).HasMaxLength(20);
        person.HasIndex(item => item.PassportNumber).IsUnique();
        person.Property(item => item.FullName).HasMaxLength(150);
    }
}
