namespace AutoService.Domain;

/// <summary>Чтение данных для аналитических отчётов.</summary>
public interface IAnalyticsRepository
{
    /// <summary>Возвращает механиков с указанной специализацией.</summary>
    public Task<IReadOnlyList<Mechanic>> ListMechanicsAsync(Specialization specialization, CancellationToken cancellationToken);

    /// <summary>Возвращает уникальных клиентов механика по ФИО.</summary>
    public Task<IReadOnlyList<Client>> ListClientsByMechanicAsync(int mechanicId, CancellationToken cancellationToken);

    /// <summary>Возвращает клиентов с двумя или более заказами за период.</summary>
    public Task<IReadOnlyList<RepeatClientCount>> ListRepeatClientsAsync(DateTime start, DateTime end, CancellationToken cancellationToken);

    /// <summary>Возвращает стоимость работ или null, если заказ отсутствует.</summary>
    public Task<decimal?> GetOrderCostAsync(int orderId, CancellationToken cancellationToken);

    /// <summary>Возвращает заданное число наиболее частых видов работ.</summary>
    public Task<IReadOnlyList<FrequentWorkTypeCount>> ListTopWorkTypesAsync(int limit, CancellationToken cancellationToken);
}
