using TransportCompany.Application.Contracts.Analytics;
using TransportCompany.Application.Contracts.Clients;
using TransportCompany.Application.Contracts.Vehicles;

namespace TransportCompany.Application.Services;

/// <summary>
/// Определяет аналитические запросы по данным транспортной компании
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// 1. Возвращает клиентов, заказывавших перевозку на транспорте указанной модели, упорядоченных по типу и наименованию
    /// </summary>
    public IReadOnlyList<ClientResponse> GetClientsByVehicleModel(int vehicleModelId);

    /// <summary>
    /// 2. Возвращает транспортные средства, находящиеся в рейсе
    /// </summary>
    public IReadOnlyList<VehicleResponse> GetVehiclesOnTrip();

    /// <summary>
    /// 3. Возвращает топ-5 водителей по количеству рейсов
    /// </summary>
    public IReadOnlyList<DriverTripCountResponse> GetTop5DriversByTripCount();

    /// <summary>
    /// 4. Возвращает количество рейсов для каждого транспортного средства
    /// </summary>
    public IReadOnlyList<VehicleTripCountResponse> GetTripCountForEachVehicle();

    /// <summary>
    /// 5. Возвращает топ-5 клиентов по общей сумме затрат на перевозки
    /// </summary>
    public IReadOnlyList<ClientTotalCostResponse> GetTop5ClientsByTotalCost();
}