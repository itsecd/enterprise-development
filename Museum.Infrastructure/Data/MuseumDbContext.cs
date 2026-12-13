using Microsoft.EntityFrameworkCore;
using Museum.Domain.Data;
using Museum.Domain.Entities;

namespace Museum.Infrastructure.Data;

/// <summary>
/// Контекст базы данных музея для Entity Framework Core.
/// </summary>
/// <param name="options">Параметры контекста EF Core.</param>
public class MuseumDbContext(DbContextOptions<MuseumDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Выставки.
    /// </summary>
    public DbSet<Exhibition> Exhibitions => Set<Exhibition>();

    /// <summary>
    /// Экскурсии.
    /// </summary>
    public DbSet<Tour> Tours => Set<Tour>();

    /// <summary>
    /// Посетители.
    /// </summary>
    public DbSet<Visitor> Visitors => Set<Visitor>();

    /// <summary>
    /// Билеты.
    /// </summary>
    public DbSet<Ticket> Tickets => Set<Ticket>();

    /// <summary>
    /// Связи экскурсий и выставок.
    /// </summary>
    public DbSet<TourExhibition> TourExhibitions => Set<TourExhibition>();

    /// <summary>
    /// Задаёт ключи, отношения и первоначальные данные для миграции.
    /// </summary>
    /// <param name="modelBuilder">Конструктор модели EF Core.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TourExhibition>()
            .HasKey(relation => new { relation.TourId, relation.ExhibitionId });

        modelBuilder.Entity<TourExhibition>()
            .HasOne(relation => relation.Tour)
            .WithMany(tour => tour.TourExhibitions)
            .HasForeignKey(relation => relation.TourId);

        modelBuilder.Entity<TourExhibition>()
            .HasOne(relation => relation.Exhibition)
            .WithMany(exhibition => exhibition.TourExhibitions)
            .HasForeignKey(relation => relation.ExhibitionId);

        modelBuilder.Entity<Ticket>()
            .HasOne(ticket => ticket.Tour)
            .WithMany(tour => tour.Tickets)
            .HasForeignKey(ticket => ticket.TourId);

        modelBuilder.Entity<Ticket>()
            .HasOne(ticket => ticket.Visitor)
            .WithMany(visitor => visitor.Tickets)
            .HasForeignKey(ticket => ticket.VisitorId);

        modelBuilder.Entity<Ticket>().Property(ticket => ticket.Price).HasPrecision(18, 2);

        // Берём тот же фиксированный набор данных, что и для тестов первой лабораторной.
        // HasData превращает эти записи в InsertData при создании миграции.
        var seed = DataSeeder.Seed();

        modelBuilder.Entity<Exhibition>().HasData(seed.Exhibitions.Select(exhibition => new
        {
            exhibition.Id,
            exhibition.Name,
            exhibition.Theme,
            exhibition.HallNumber,
            exhibition.StartDate,
            exhibition.EndDate
        }).ToArray());

        modelBuilder.Entity<Visitor>().HasData(seed.Visitors.Select(visitor => new
        {
            visitor.Id,
            visitor.FullName,
            visitor.Phone,
            visitor.BirthDate
        }).ToArray());

        modelBuilder.Entity<Tour>().HasData(seed.Tours.Select(tour => new
        {
            tour.Id,
            tour.StartDateTime,
            tour.Duration
        }).ToArray());

        modelBuilder.Entity<TourExhibition>().HasData(seed.TourExhibitions.Select(relation => new
        {
            relation.TourId,
            relation.ExhibitionId
        }).ToArray());

        modelBuilder.Entity<Ticket>().HasData(seed.Tickets.Select(ticket => new
        {
            ticket.Id,
            ticket.TourId,
            ticket.VisitorId,
            ticket.Type,
            ticket.Price
        }).ToArray());
    }
}
