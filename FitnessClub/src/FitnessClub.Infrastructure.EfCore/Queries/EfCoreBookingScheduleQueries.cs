using FitnessClub.Contracts.Dtos.Edit;
using FitnessClub.Contracts.Interfaces;
using FitnessClub.Shared.Enums;
using FitnessClub.Infrastructure.EfCore.Persistence;
using FitnessClub.Infrastructure.EfCore.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Infrastructure.EfCore.Queries;

internal sealed class EfCoreBookingScheduleQueries(FitnessClubDbContext dbContext) : IBookingScheduleQueries
{
    public async Task<BookingConflict?> FindConflictAsync(
        BookingEditDto candidate,
        int? excludingBookingId,
        CancellationToken cancellationToken)
    {
        var start = candidate.DateTime;
        var end = BookingDbFunctions.AddTime(start, candidate.Duration);
        var overlapping = dbContext.Bookings.Where(booking =>
            booking.Id != excludingBookingId &&
            booking.DateTime < end &&
            start < BookingDbFunctions.AddTime(booking.DateTime, booking.Duration));

        if (await overlapping.AnyAsync(booking => booking.Hall.Id == candidate.HallId, cancellationToken))
            return BookingConflict.Hall;

        if (await overlapping.AnyAsync(booking => booking.Trainer.Id == candidate.TrainerId, cancellationToken))
            return BookingConflict.Trainer;

        if (await overlapping.AnyAsync(booking => booking.Client.Id == candidate.ClientId, cancellationToken))
            return BookingConflict.Client;

        return null;
    }
}
