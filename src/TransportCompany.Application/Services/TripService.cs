using TransportCompany.Application.Contracts.Trips;
using TransportCompany.Application.Exceptions;
using TransportCompany.Application.Mapping;
using TransportCompany.Domain.Models;
using TransportCompany.Domain.Repositories;
using TransportCompany.Domain.Shared.Enums;

namespace TransportCompany.Application.Services;

/// <summary>
/// Сервис для выполнения CRUD-операций с рейсами
/// </summary>
public class TripService(
    IRepository<Trip> tripRepository,
    IRepository<Driver> driverRepository,
    IRepository<Vehicle> vehicleRepository,
    IRepository<Client> clientRepository)
    : ICrudService<TripRequest, TripResponse>
{
    /// <inheritdoc />
    public IReadOnlyList<TripResponse> GetAll() =>
        tripRepository.GetAll().Select(trip => trip.ToResponse()).ToList();

    /// <inheritdoc />
    public TripResponse? GetById(int id) =>
        tripRepository.GetById(id)?.ToResponse();

    /// <inheritdoc />
    public TripResponse Add(TripRequest request)
    {
        if (request.Status == TripStatus.Completed)
            throw new BusinessValidationException("Нельзя создать рейс сразу в завершённом статусе.");

        var (driver, vehicle, client) = ValidateAndResolve(request, currentTripId: null);
        return tripRepository.Add(request.ToEntity(driver, vehicle, client)).ToResponse();
    }

    /// <inheritdoc />
    public bool Update(int id, TripRequest request)
    {
        var existing = tripRepository.GetById(id);
        if (existing is null)
            return false;

        if (existing.Status == TripStatus.Completed && request.Status != TripStatus.Completed)
            throw new ConflictException("Нельзя изменить статус уже завершённого рейса.");

        var (driver, vehicle, client) = ValidateAndResolve(request, id);
        existing.UpdateFrom(request, driver, vehicle, client);
        return true;
    }

    /// <inheritdoc />
    public bool Delete(int id) =>
        tripRepository.Delete(id);

    /// <summary>
    /// Проверяет совместимость категории прав водителя с требуемой категорией транспортного средства
    /// </summary>
    internal static bool HasCompatibleLicense(LicenseCategory driverCategory, LicenseCategory requiredCategory) =>
        driverCategory == requiredCategory ||
        (driverCategory == LicenseCategory.CE && requiredCategory == LicenseCategory.C);

    private (Driver Driver, Vehicle Vehicle, Client Client) ValidateAndResolve(
        TripRequest request,
        int? currentTripId)
    {
        if (string.IsNullOrWhiteSpace(request.DeparturePoint) || string.IsNullOrWhiteSpace(request.DestinationPoint))
            throw new BusinessValidationException("Пункты отправления и назначения не могут быть пустыми.");

        if (string.Equals(request.DeparturePoint.Trim(), request.DestinationPoint.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new BusinessValidationException("Пункт отправления и пункт назначения не могут совпадать.");

        if (request.DepartureDate == default)
            throw new BusinessValidationException("Необходимо указать корректную дату отправления.");

        var driver = driverRepository.GetById(request.DriverId)
            ?? throw new ReferenceNotFoundException("Водитель", request.DriverId);

        var vehicle = vehicleRepository.GetById(request.VehicleId)
            ?? throw new ReferenceNotFoundException("Транспортное средство", request.VehicleId);

        var client = clientRepository.GetById(request.ClientId)
            ?? throw new ReferenceNotFoundException("Клиент", request.ClientId);

        if (request.CargoWeight > vehicle.Model.Capacity)
        {
            throw new BusinessValidationException(
                $"Вес груза ({request.CargoWeight} т) превышает грузоподъёмность модели «{vehicle.Model.Name}» ({vehicle.Model.Capacity} т).");
        }

        if (!HasCompatibleLicense(driver.LicenseCategory, vehicle.Model.RequiredLicenseCategory))
        {
            throw new BusinessValidationException(
                $"Категория прав водителя ({driver.LicenseCategory}) не соответствует требуемой для модели «{vehicle.Model.Name}» ({vehicle.Model.RequiredLicenseCategory}).");
        }

        if (request.Status == TripStatus.InProgress)
        {
            var activeDriverTrip = tripRepository.GetAll().FirstOrDefault(trip =>
                trip.Id != currentTripId &&
                trip.Status == TripStatus.InProgress &&
                trip.Driver.Id == driver.Id);

            if (activeDriverTrip is not null)
            {
                throw new ConflictException(
                    $"Водитель с идентификатором {driver.Id} уже участвует в активном рейсе {activeDriverTrip.Id}.");
            }

            var activeVehicleTrip = tripRepository.GetAll().FirstOrDefault(trip =>
                trip.Id != currentTripId &&
                trip.Status == TripStatus.InProgress &&
                trip.Vehicle.Id == vehicle.Id);

            if (activeVehicleTrip is not null)
            {
                throw new ConflictException(
                    $"Транспортное средство с идентификатором {vehicle.Id} уже занято в активном рейсе {activeVehicleTrip.Id}.");
            }
        }

        if (request.Status is TripStatus.Planned or TripStatus.InProgress)
        {
            var driverTripOnSameDate = tripRepository.GetAll().FirstOrDefault(trip =>
                trip.Id != currentTripId &&
                trip.Status != TripStatus.Completed &&
                trip.DepartureDate == request.DepartureDate &&
                trip.Driver.Id == driver.Id);

            if (driverTripOnSameDate is not null)
            {
                throw new ConflictException(
                    $"Водитель с идентификатором {driver.Id} уже назначен на рейс {driverTripOnSameDate.Id} на дату {request.DepartureDate:yyyy-MM-dd}.");
            }

            var vehicleTripOnSameDate = tripRepository.GetAll().FirstOrDefault(trip =>
                trip.Id != currentTripId &&
                trip.Status != TripStatus.Completed &&
                trip.DepartureDate == request.DepartureDate &&
                trip.Vehicle.Id == vehicle.Id);

            if (vehicleTripOnSameDate is not null)
            {
                throw new ConflictException(
                    $"Транспортное средство с идентификатором {vehicle.Id} уже занято в рейсе {vehicleTripOnSameDate.Id} на дату {request.DepartureDate:yyyy-MM-dd}.");
            }
        }

        return (driver, vehicle, client);
    }
}