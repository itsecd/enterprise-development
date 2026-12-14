using FitnesClub.Domain.Entities;
using FitnesClub.Domain.Interfaces;
using FitnesClub.Data.Data;
using System.ComponentModel.DataAnnotations;

namespace FitnesClub.Data.Repositories;

/// <summary>
/// Репозиторий для хранения и управления записями на тренировки в оперативной памяти.
/// </summary>
public class InMemoryBookingRepo : IRepository<Booking, Guid>
{
    private readonly List<Booking> _bookings = [..DataSeeder.Bookings];

    /// <inheritdoc />
    public Task CreateAsync(Booking booking)
    {
        if (booking.Id == Guid.Empty)
        {
            booking.Id = Guid.NewGuid();
        }

        _bookings.Add(booking);

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<Booking?> ReadAsync(Guid id)
    {
        var booking = _bookings.FirstOrDefault(b => b.Id == id);
        return Task.FromResult(booking);
    }

    /// <inheritdoc />
    public Task<List<Booking>> ReadAllAsync()
    {
        List<Booking> bookings = [.. _bookings];
        return Task.FromResult(bookings);
    }

    /// <inheritdoc />
    public Task UpdateAsync(Booking updatedBooking)
    {
        var index = _bookings.FindIndex(b => b.Id == updatedBooking.Id);
        if (index != -1)
        {
            _bookings[index] = updatedBooking;
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task DeleteAsync(Guid id)
    {
        _bookings.RemoveAll(b => b.Id == id);

        return Task.CompletedTask;
    }
}