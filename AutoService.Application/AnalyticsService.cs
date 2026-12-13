using AutoService.Contracts;
using AutoService.Domain;

namespace AutoService.Application;

internal sealed class AnalyticsService(
    IAnalyticsRepository analytics, IMechanicRepository mechanics, IWorkTypeRepository workTypes, TimeProvider clock)
    : IAnalyticsService
{
    public async Task<IReadOnlyList<MechanicResponse>> GetMechanicsByWorkTypeAsync(
        int workTypeId, CancellationToken cancellationToken)
    {
        var workType = await workTypes.FindAsync(workTypeId, cancellationToken)
            ?? throw new ResourceNotFoundException(nameof(WorkType), workTypeId);
        var result = await analytics.ListMechanicsAsync(workType.Category, cancellationToken);

        return [.. result.Select(EntityMapping.ToResponse)];
    }

    public async Task<IReadOnlyList<ClientResponse>> GetClientsByMechanicAsync(int mechanicId, CancellationToken cancellationToken)
    {
        if (await mechanics.FindAsync(mechanicId, cancellationToken) is null)
        {
            throw new ResourceNotFoundException(nameof(Mechanic), mechanicId);
        }

        var result = await analytics.ListClientsByMechanicAsync(mechanicId, cancellationToken);

        return [.. result.Select(EntityMapping.ToResponse)];
    }

    public async Task<IReadOnlyList<RepeatClientResponse>> GetRepeatClientsAsync(
        DateTimeOffset? referenceDate, CancellationToken cancellationToken)
    {
        var end = (referenceDate ?? clock.GetUtcNow()).UtcDateTime;
        if (end < DateTime.MinValue.AddMonths(1))
        {
            throw InputValidation.Invalid(nameof(referenceDate), "The reference date must allow a one-month lookback.");
        }

        var result = await analytics.ListRepeatClientsAsync(end.AddMonths(-1), end, cancellationToken);

        return [.. result.Select(EntityMapping.ToResponse)];
    }

    public async Task<OrderCostResponse> GetOrderCostAsync(int orderId, CancellationToken cancellationToken)
    {
        var cost = await analytics.GetOrderCostAsync(orderId, cancellationToken)
            ?? throw new ResourceNotFoundException(nameof(Order), orderId);

        return new(orderId, cost);
    }

    public async Task<IReadOnlyList<FrequentWorkTypeResponse>> GetTopWorkTypesAsync(CancellationToken cancellationToken)
    {
        var result = await analytics.ListTopWorkTypesAsync(5, cancellationToken);

        return [.. result.Select(EntityMapping.ToResponse)];
    }
}
