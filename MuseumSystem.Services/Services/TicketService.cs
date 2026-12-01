using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using MuseumSystem.Contracts.Interfaces;
using MuseumSystem.Contracts.Models;
using MuseumSystem.Domain.Entities;
using MuseumSystem.Domain.Interfaces;
using MuseumSystem.Services.Mappers;

namespace MuseumSystem.Services.Services;

/// <summary>
/// Сервис управления билетами
/// Дополнительно принимает пачки контрактов из шины сообщений
/// </summary>
/// <param name="repository">Репозиторий билетов</param>
/// <param name="excursionRepository">Репозиторий экскурсий</param>
/// <param name="visitorRepository">Репозиторий посетителей</param>
/// <param name="logger">Логгер</param>
public class TicketService(
    IRepository<Ticket> repository,
    IRepository<Excursion> excursionRepository,
    IRepository<Visitor> visitorRepository,
    ILogger<TicketService> logger) : ITicketService, ITicketBatchReceiver
{
    public async Task<IEnumerable<TicketResponse>> GetAllAsync()
    {
        var tickets = await repository.GetAllAsync(nameof(Ticket.Visitor), nameof(Ticket.Excursion));
        return tickets.Select(TicketMapper.ToDto);
    }

    public async Task<TicketResponse?> GetByIdAsync(int id)
    {
        var entity = await repository.GetByIdAsync(id);
        return entity?.ToDto();
    }

    public async Task<TicketResponse> CreateAsync(TicketCreateRequest request)
    {
        var excursion = await excursionRepository.GetByIdAsync(request.ExcursionId);
        var visitor = await visitorRepository.GetByIdAsync(request.VisitorId);

        if (excursion == null || visitor == null)
        {
            logger.LogError("Ошибка: Экскурсия {ExcursionId} или посетитель {VisitorId} не найдены", request.ExcursionId, request.VisitorId);
            throw new ArgumentException("Экскурсия или посетитель не найдены");
        }

        logger.LogInformation("Создание билета для экскурсии {ExcursionId}", request.ExcursionId);
        var entity = request.ToEntity(excursion, visitor);
        var created = await repository.AddAsync(entity);
        return created.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, TicketUpdateRequest request)
    {
        var entity = await repository.GetByIdAsync(id);
        if (entity == null) return false;

        var excursion = await excursionRepository.GetByIdAsync(request.ExcursionId);
        var visitor = await visitorRepository.GetByIdAsync(request.VisitorId);

        if (excursion == null || visitor == null) return false;

        entity.UpdateEntity(request, excursion, visitor);
        var updated = await repository.UpdateAsync(entity);
        return updated != null;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await repository.DeleteAsync(id);
    }

    /// <inheritdoc />
    public async Task<BatchReceiveResult> ReceiveBatchAsync(
        IList<TicketCreateRequest> batch,
        CancellationToken cancellationToken)
    {
        var saved = 0;
        var rejected = new List<RejectedTicket>();

        foreach (var request in batch)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Контракты приходят из шины, поэтому проверяем их вручную
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(
                request,
                new ValidationContext(request),
                validationResults,
                validateAllProperties: true);

            if (!isValid)
            {
                var reason = string.Join("; ", validationResults.Select(r => r.ErrorMessage));
                rejected.Add(new RejectedTicket(request, reason));
                continue;
            }

            try
            {
                await CreateAsync(request);
                saved++;
            }
            catch (ArgumentException ex)
            {
                // Экскурсия или посетитель не найдены, пачка продолжает обрабатываться
                rejected.Add(new RejectedTicket(request, ex.Message));
            }
        }

        return new BatchReceiveResult(saved, rejected);
    }
}