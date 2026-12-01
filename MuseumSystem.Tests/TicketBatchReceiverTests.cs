using Microsoft.Extensions.Logging.Abstractions;
using MuseumSystem.Contracts.Models;
using MuseumSystem.Domain.Data;
using MuseumSystem.Domain.Entities;
using MuseumSystem.Infrastructure.InMemory.Repositories;
using MuseumSystem.Services.Services;
using MuseumSystem.Shared.Enums;

namespace MuseumSystem.Tests;

/// <summary>
/// Тесты приема пачек контрактов билетов из шины сообщений
/// </summary>
public class TicketBatchReceiverTests
{
    private static TicketService CreateService(out InMemoryRepository<Ticket> ticketRepo)
    {
        var excursions = MuseumDataSeeder.GetExcursions(MuseumDataSeeder.GetExhibitions());
        var excursionRepo = new InMemoryRepository<Excursion>(excursions);
        var visitorRepo = new InMemoryRepository<Visitor>(MuseumDataSeeder.GetVisitors());
        var visitors = MuseumDataSeeder.GetVisitors();

        ticketRepo = new InMemoryRepository<Ticket>(MuseumDataSeeder.GetTickets(excursions, visitors));

        return new TicketService(ticketRepo, excursionRepo, visitorRepo, NullLogger<TicketService>.Instance);
    }

    [Fact]
    public async Task ReceiveBatchAsync_ValidTickets_AllSaved()
    {
        // Arrange
        var service = CreateService(out var ticketRepo);
        var before = (await ticketRepo.GetAllAsync()).Count();

        var batch = new List<TicketCreateRequest>
        {
            new() { ExcursionId = 1, VisitorId = 1, Type = TicketType.Adult, Price = 1000m },
            new() { ExcursionId = 2, VisitorId = 2, Type = TicketType.Discounted, Price = 500m },
            new() { ExcursionId = 3, VisitorId = 3, Type = TicketType.Adult, Price = 1500m }
        };

        // Act
        var result = await service.ReceiveBatchAsync(batch, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(3, result.Saved);
        Assert.Empty(result.Rejected);

        var after = (await ticketRepo.GetAllAsync()).Count();
        Assert.Equal(before + 3, after);
    }

    [Fact]
    public async Task ReceiveBatchAsync_InvalidTickets_RejectedWithoutStoppingBatch()
    {
        // Arrange
        var service = CreateService(out var ticketRepo);
        var before = (await ticketRepo.GetAllAsync()).Count();

        var batch = new List<TicketCreateRequest>
        {
            // Валидный билет
            new() { ExcursionId = 1, VisitorId = 1, Type = TicketType.Adult, Price = 1000m },
            // Нарушено ограничение Range: идентификатор экскурсии равен нулю
            new() { ExcursionId = 0, VisitorId = 1, Type = TicketType.Adult, Price = 1000m },
            // Экскурсии с таким номером нет в базе
            new() { ExcursionId = 9999, VisitorId = 1, Type = TicketType.Adult, Price = 1000m }
        };

        // Act
        var result = await service.ReceiveBatchAsync(batch, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(1, result.Saved);
        Assert.Equal(2, result.Rejected.Count);

        var after = (await ticketRepo.GetAllAsync()).Count();
        Assert.Equal(before + 1, after);
    }

    [Fact]
    public async Task ReceiveBatchAsync_EmptyBatch_NothingSaved()
    {
        // Arrange
        var service = CreateService(out _);

        // Act
        var result = await service.ReceiveBatchAsync([], TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(0, result.Saved);
        Assert.Empty(result.Rejected);
    }
}