using FitnessClub.Domain.Entities;
using FitnessClub.Domain.Interfaces;
using FitnessClub.Contracts.Dtos.Edit;
using FitnessClub.Contracts.Interfaces;
using FitnessClub.Shared.Enums;

namespace FitnessClub.Infrastructure.InMemory.Queries;

internal sealed class InMemoryBookingScheduleQueries(IRepository<Booking> bookingRepository) : IBookingScheduleQueries
{
    public async Task<BookingConflict?> FindConflictAsync(
        BookingEditDto candidate,
        int? excludingBookingId,
        CancellationToken cancellationToken)
    {
        var start = candidate.DateTime;
        var end = start + candidate.Duration;
        var bookings = await bookingRepository.GetAllAsync(cancellationToken);
        var overlapping = bookings.Where(booking =>
            booking.Id != excludingBookingId &&
            booking.DateTime < end &&
            start < booking.DateTime + booking.Duration).ToArray();

        if (overlapping.Any(booking => booking.Hall.Id == candidate.HallId))
            return BookingConflict.Hall;

        if (overlapping.Any(booking => booking.Trainer.Id == candidate.TrainerId))
            return BookingConflict.Trainer;

        if (overlapping.Any(booking => booking.Client.Id == candidate.ClientId))
            return BookingConflict.Client;

        return null;
    }
}
