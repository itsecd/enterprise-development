using AutoService.Contracts;

namespace AutoService.Application;

/// <summary>Аналитические отчёты автосервиса.</summary>
public interface IAnalyticsService
{
    /// <summary>Возвращает механиков по специализации для вида работ.</summary>
    public Task<IReadOnlyList<MechanicResponse>> GetMechanicsByWorkTypeAsync(int workTypeId, CancellationToken cancellationToken);

    /// <summary>Возвращает уникальных клиентов механика по ФИО.</summary>
    public Task<IReadOnlyList<ClientResponse>> GetClientsByMechanicAsync(int mechanicId, CancellationToken cancellationToken);

    /// <summary>Возвращает число заказов клиентов с повторными обращениями за последний месяц.</summary>
    public Task<IReadOnlyList<RepeatClientResponse>> GetRepeatClientsAsync(DateTimeOffset? referenceDate, CancellationToken cancellationToken);

    /// <summary>Возвращает общую стоимость работ по заказу.</summary>
    public Task<OrderCostResponse> GetOrderCostAsync(int orderId, CancellationToken cancellationToken);

    /// <summary>Возвращает до пяти наиболее частых видов работ.</summary>
    public Task<IReadOnlyList<FrequentWorkTypeResponse>> GetTopWorkTypesAsync(CancellationToken cancellationToken);
}
