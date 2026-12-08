using FitnessGym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitnessGym.Infrastructure.EFCore.Configurations;

/// <summary>
/// Конфигурация сущности учётной записи
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder
            .HasKey(u => u.Id)
            .HasName("pk_users");

        builder
            .Property(u => u.Username)
            .HasMaxLength(50);

        builder
            .Property(u => u.PasswordHash)
            .HasMaxLength(256);

        builder
            .HasIndex(u => u.Username)
            .IsUnique()
            .HasDatabaseName("ix_users_username");

        builder.HasData(new User
        {
            Id = 1,
            Username = "admin",
            PasswordHash = "AQAAAAEAAYagAAAAEEKtzNr7O60VN+CzeY0pQZqpn0LxdVPC7cTL8gt3czTrqdDVsnDarYkqrVeQkumz5g=="
        });
    }
}
