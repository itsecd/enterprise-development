using FitnessClub.Application.Exceptions;
using FitnessClub.Contracts.Interfaces;
using Microsoft.Extensions.Logging;
using FitnessClub.Shared.Enums;
using FitnessClub.Contracts.Dtos.Edit;

namespace FitnessClub.Application.Validation;

/// <summary>
/// Проверяет доступность расписания для бронирования
/// </summary>
/// <param name="scheduleQueries">Запросы к расписанию бронирований</param>
/// <param name="logger">Регистратор событий проверки</param>
public class BookingScheduleValidator(
    IBookingScheduleQueries scheduleQueries,
    ILogger<BookingScheduleValidator> logger)
{
    /// <summary>
    /// Проверяет доступность времени для указанного бронирования
    /// </summary>
    /// <param name="candidate">Бронирование, для которого проверяется доступность времени</param>
    /// <param name="excludingBookingId">Идентификатор бронирования, исключаемого из проверки при обновлении</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Задача асинхронной проверки</returns>
    public async Task EnsureAvailableAsync(
        BookingEditDto candidate,
        int? excludingBookingId = null,
        CancellationToken cancellationToken = default)
    {
        var conflict = await scheduleQueries.FindConflictAsync(candidate, excludingBookingId, cancellationToken);
        switch (conflict)
        {
            case BookingConflict.Hall:
                logger.LogWarning("Зал {HallId} уже занят в выбранное время", candidate.HallId);
                throw new ConflictException("Зал уже занят в выбранное время.");
            case BookingConflict.Trainer:
                logger.LogWarning("У тренера {TrainerId} уже есть занятие в выбранное время", candidate.TrainerId);
                throw new ConflictException("У тренера уже есть занятие в выбранное время.");
            case BookingConflict.Client:
                logger.LogWarning("У клиента {ClientId} уже есть занятие в выбранное время", candidate.ClientId);
                throw new ConflictException("У клиента уже есть занятие в выбранное время.");
        }
        logger.LogInformation("Это время доступно для бронирования");
    }
}
