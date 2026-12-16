using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Infrastructure.EfCore.Persistence.Configurations;

internal static class BookingDbFunctions
{
    internal static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDbFunction(() => AddTime(default, default))
            .HasName("ADDTIME")
            .IsBuiltIn();
    }

    internal static DateTime AddTime(DateTime start, TimeSpan duration) => start + duration;
}
