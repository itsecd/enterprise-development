using TransportCompany.Application.Contracts.Vehicles;
using TransportCompany.Application.Exceptions;
using TransportCompany.Application.Mapping;
using TransportCompany.Domain.Models;
using TransportCompany.Domain.Repositories;

namespace TransportCompany.Application.Services;

/// <summary>
/// Сервис для выполнения CRUD-операций с парком транспортных средств
/// </summary>
public class VehicleService(
    IRepository<Vehicle> vehicleRepository,
    IRepository<VehicleModel> modelRepository,
    IRepository<Trip> tripRepository)
    : ICrudService<VehicleRequest, VehicleResponse>
{
    /// <inheritdoc />
    public IReadOnlyList<VehicleResponse> GetAll() =>
        vehicleRepository.GetAll().Select(vehicle => vehicle.ToResponse()).ToList();

    /// <inheritdoc />
    public VehicleResponse? GetById(int id) =>
        vehicleRepository.GetById(id)?.ToResponse();

    /// <inheritdoc />
    public VehicleResponse Add(VehicleRequest request)
    {
        var model = ValidateAndGetModel(request, currentVehicleId: null);
        return vehicleRepository.Add(request.ToEntity(model)).ToResponse();
    }

    /// <inheritdoc />
    public bool Update(int id, VehicleRequest request)
    {
        var existing = vehicleRepository.GetById(id);
        if (existing is null)
            return false;

        var model = ValidateAndGetModel(request, id);

        var overloadedTrip = tripRepository.GetAll().FirstOrDefault(trip =>
            trip.Vehicle.Id == id && trip.CargoWeight > model.Capacity);

        if (overloadedTrip is not null)
        {
            throw new ConflictException(
                $"Нельзя сменить модель на «{model.Name}» ({model.Capacity} т): в рейсе {overloadedTrip.Id} вес груза составляет {overloadedTrip.CargoWeight} т.");
        }

        var incompatibleTrip = tripRepository.GetAll().FirstOrDefault(trip =>
            trip.Vehicle.Id == id &&
            !TripService.HasCompatibleLicense(trip.Driver.LicenseCategory, model.RequiredLicenseCategory));

        if (incompatibleTrip is not null)
        {
            throw new ConflictException(
                $"Нельзя сменить модель на «{model.Name}» (требуется {model.RequiredLicenseCategory}): в рейсе {incompatibleTrip.Id} назначен водитель с категорией {incompatibleTrip.Driver.LicenseCategory}.");
        }

        existing.UpdateFrom(request, model);
        return vehicleRepository.Update(id, existing);
    }

    /// <inheritdoc />
    public bool Delete(int id)
    {
        if (vehicleRepository.GetById(id) is null)
            return false;

        if (tripRepository.GetAll().Any(trip => trip.Vehicle.Id == id))
            throw new ConflictException($"Невозможно удалить транспортное средство с идентификатором {id}, так как оно участвует в рейсах.");

        return vehicleRepository.Delete(id);
    }

    private VehicleModel ValidateAndGetModel(VehicleRequest request, int? currentVehicleId)
    {
        if (string.IsNullOrWhiteSpace(request.LicensePlate))
            throw new BusinessValidationException("Государственный регистрационный номер не может быть пустым.");

        var normalizedPlate = request.LicensePlate.Trim();
        var duplicateExists = vehicleRepository.GetAll().Any(vehicle =>
            vehicle.Id != currentVehicleId &&
            string.Equals(vehicle.LicensePlate, normalizedPlate, StringComparison.OrdinalIgnoreCase));

        if (duplicateExists)
            throw new ConflictException($"Транспортное средство с госномером «{normalizedPlate}» уже существует.");

        return modelRepository.GetById(request.ModelId)
            ?? throw new ReferenceNotFoundException("Модель транспортного средства", request.ModelId);
    }
}