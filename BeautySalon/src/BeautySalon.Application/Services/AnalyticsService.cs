using BeautySalon.Application.Exceptions;
using BeautySalon.Application.Mapping;
using BeautySalon.Contracts.Dto;
using BeautySalon.Contracts.Interfaces;
using BeautySalon.Domain.Interfaces;

namespace BeautySalon.Application.Services;

/// <summary>
/// Аналитические запросы по данным салона красоты. Выборки выполняются на стороне хранилища
/// </summary>
public class AnalyticsService(
    IMasterRepository masterRepository,
    IAppointmentRepository appointmentRepository) : IAnalyticsService
{
    private static readonly TimeOnly WorkDayStart = new(9, 0);
    private static readonly TimeOnly WorkDayEnd = new(18, 0);

    /// <inheritdoc />
    public async Task<IReadOnlyList<MasterDto>> GetExperiencedMastersAsync(
        int minExperienceYears = 5, CancellationToken cancellationToken = default)
    {
        var masters = await masterRepository.GetExperiencedAsync(minExperienceYears, cancellationToken);

        return [.. masters.Select(m => m.ToDto())];
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TimeSlotDto>> GetFreeSlotsAsync(
        int masterId, DateOnly date, CancellationToken cancellationToken = default)
    {
        _ = await masterRepository.GetByIdAsync(masterId, cancellationToken)
            ?? throw new NotFoundException("Мастер", masterId);

        var dayStart = date.ToDateTime(WorkDayStart);
        var dayEnd = date.ToDateTime(WorkDayEnd);

        // Занятые интервалы мастера в этот день, начинающиеся до конца рабочего дня
        var appointments = await appointmentRepository.GetForMasterOnDateAsync(masterId, date, cancellationToken);
        var busySlots = appointments
            .Where(a => a.DateTime < dayEnd)
            .Select(a => (Start: a.DateTime, End: a.DateTime + a.Service.Duration));

        List<TimeSlotDto> freeSlots = [];

        // freeFrom - момент, начиная с которого мастер свободен после уже обработанных записей
        var freeFrom = dayStart;
        foreach (var (start, end) in busySlots)
        {
            // Между концом предыдущей записи и началом этой есть промежуток - это свободное окно
            if (start > freeFrom)
            {
                freeSlots.Add(new TimeSlotDto(freeFrom, start));
            }

            // Записи могут пересекаться, поэтому двигаем границу только вперёд
            freeFrom = end > freeFrom ? end : freeFrom;
        }

        // Остаток рабочего дня после последней записи
        if (freeFrom < dayEnd)
        {
            freeSlots.Add(new TimeSlotDto(freeFrom, dayEnd));
        }

        return freeSlots;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PopularServiceDto>> GetPopularServicesAsync(
        int top = 5, CancellationToken cancellationToken = default)
    {
        var leaders = await appointmentRepository.GetPopularServicesAsync(top, cancellationToken);

        return [.. leaders.Select(x => new PopularServiceDto(x.Service.Name, x.AppointmentsCount))];
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RepeatClientDto>> GetRepeatClientsAsync(
        int year, int month, CancellationToken cancellationToken = default)
    {
        var clients = await appointmentRepository.GetRepeatClientsAsync(year, month, cancellationToken);

        return [.. clients.Select(x => new RepeatClientDto(x.Client.ToDto(), x.AppointmentsCount))];
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ClientWithMastersDto>> GetClientsWithMultipleMastersAsync(
        CancellationToken cancellationToken = default)
    {
        var clients = await appointmentRepository.GetClientsWithMultipleMastersAsync(cancellationToken);

        return [.. clients.Select(x => new ClientWithMastersDto(
            x.Client.ToDto(),
            [.. x.Masters.Select(m => m.ToDto())]))];
    }
}
