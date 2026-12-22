using TransportCompany.Application.Contracts.Analytics;
using TransportCompany.Application.Contracts.Clients;
using TransportCompany.Application.Contracts.Vehicles;
using TransportCompany.Application.Mapping;
using TransportCompany.Domain.Models;
using TransportCompany.Domain.Repositories;

namespace TransportCompany.Application.Services;

/// <summary>
/// Сервис для выполнения аналитических запросов по данным транспортной компании
/// </summary>
public class AnalyticsService(
    IRepository<Trip> tripRepository,
    IRepository<Vehicle> vehicleRepository) : IAnalyticsService
{
    /// <summary>
    /// 1. Возвращает клиентов, заказывавших перевозку на транспорте указанной модели, упорядоченных по типу и наименованию
    /// </summary>
    public IReadOnlyList<ClientResponse> GetClientsByVehicleModel(int vehicleModelId) =>
        tripRepository.GetAll()
            .Where(trip => trip.Vehicle.Model.Id == vehicleModelId)
            .Select(trip => trip.Client)
            .DistinctBy(client => client.Id)
            .OrderBy(client => client.Type)
            .ThenBy(client => client.DisplayName)
            .Select(client => client.ToResponse())
            .ToList();

    /// <summary>
    /// 2. Возвращает транспортные средства, находящиеся в рейсе
    /// </summary>
    public IReadOnlyList<VehicleResponse> GetVehiclesOnTrip() =>
        tripRepository.GetAll()
            .Where(trip => trip.IsActive)
            .Select(trip => trip.Vehicle)
            .DistinctBy(vehicle => vehicle.Id)
            .OrderBy(vehicle => vehicle.Id)
            .Select(vehicle => vehicle.ToResponse())
            .ToList();

    /// <summary>
    /// 3. Возвращает топ-5 водителей по количеству рейсов
    /// </summary>
    public IReadOnlyList<DriverTripCountResponse> GetTop5DriversByTripCount() =>
        tripRepository.GetAll()
            .GroupBy(trip => trip.Driver.Id)
            .Select(group => new
            {
                group.First().Driver,
                TripCount = group.Count()
            })
            .OrderByDescending(item => item.TripCount)
            .ThenBy(item => item.Driver.Id)
            .Take(5)
            .Select(item => new DriverTripCountResponse
            {
                Driver = item.Driver.ToResponse(),
                TripCount = item.TripCount
            })
            .ToList();

    /// <summary>
    /// 4. Возвращает количество рейсов для каждого транспортного средства
    /// </summary>
    public IReadOnlyList<VehicleTripCountResponse> GetTripCountForEachVehicle() =>
        vehicleRepository.GetAll()
            .GroupJoin(
                tripRepository.GetAll(),
                vehicle => vehicle.Id,
                trip => trip.Vehicle.Id,
                (vehicle, trips) => new VehicleTripCountResponse
                {
                    Vehicle = vehicle.ToResponse(),
                    TripCount = trips.Count()
                })
            .OrderBy(item => item.Vehicle.Id)
            .ToList();

    /// <summary>
    /// 5. Возвращает топ-5 клиентов по сумме затрат на перевозки
    /// </summary>
    public IReadOnlyList<ClientTotalCostResponse> GetTop5ClientsByTotalCost() =>
        tripRepository.GetAll()
            .GroupBy(trip => trip.Client.Id)
            .Select(group => new
            {
                group.First().Client,
                TotalCost = group.Sum(trip => trip.Cost)
            })
            .OrderByDescending(item => item.TotalCost)
            .ThenBy(item => item.Client.Id)
            .Take(5)
            .Select(item => new ClientTotalCostResponse
            {
                Client = item.Client.ToResponse(),
                TotalCost = item.TotalCost
            })
            .ToList();
}