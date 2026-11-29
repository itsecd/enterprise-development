using TransportCompany.Application.Contracts.VehicleModels;
using TransportCompany.Application.Exceptions;
using TransportCompany.Application.Mapping;
using TransportCompany.Domain.Models;
using TransportCompany.Domain.Repositories;

namespace TransportCompany.Application.Services;

/// <summary>
/// Сервис для выполнения CRUD-операций со справочником моделей транспортных средств
/// </summary>
public class VehicleModelService(
    IRepository<VehicleModel> modelRepository,
    IRepository<Vehicle> vehicleRepository,
    IRepository<Trip> tripRepository)
    : ICrudService<VehicleModelRequest, VehicleModelResponse>
{
    /// <inheritdoc />
    public IReadOnlyList<VehicleModelResponse> GetAll() =>
        modelRepository.GetAll().Select(model => model.ToResponse()).ToList();

    /// <inheritdoc />
    public VehicleModelResponse? GetById(int id) =>
        modelRepository.GetById(id)?.ToResponse();

    /// <inheritdoc />
    public VehicleModelResponse Add(VehicleModelRequest request)
    {
        ValidateRequest(request);
        return modelRepository.Add(request.ToEntity()).ToResponse();
    }

    /// <inheritdoc />
    public bool Update(int id, VehicleModelRequest request)
    {
        var existing = modelRepository.GetById(id);
        if (existing is null)
            return false;

        ValidateRequest(request);

        var overloadedTrip = tripRepository.GetAll().FirstOrDefault(trip =>
            trip.Vehicle.Model.Id == id && trip.CargoWeight > request.Capacity);

        if (overloadedTrip is not null)
        {
            throw new ConflictException(
                $"Нельзя уменьшить грузоподъёмность до {request.Capacity} т: в рейсе {overloadedTrip.Id} вес груза составляет {overloadedTrip.CargoWeight} т.");
        }

        var incompatibleTrip = tripRepository.GetAll().FirstOrDefault(trip =>
            trip.Vehicle.Model.Id == id &&
            !TripService.HasCompatibleLicense(trip.Driver.LicenseCategory, request.RequiredLicenseCategory));

        if (incompatibleTrip is not null)
        {
            throw new ConflictException(
                $"Нельзя изменить требуемую категорию прав на {request.RequiredLicenseCategory}: в рейсе {incompatibleTrip.Id} назначен водитель с категорией {incompatibleTrip.Driver.LicenseCategory}.");
        }

        existing.UpdateFrom(request);
        return modelRepository.Update(id, existing);
    }

    /// <inheritdoc />
    public bool Delete(int id)
    {
        if (modelRepository.GetById(id) is null)
            return false;

        if (vehicleRepository.GetAll().Any(vehicle => vehicle.Model.Id == id))
            throw new ConflictException($"Невозможно удалить модель с идентификатором {id}, так как к ней привязаны транспортные средства.");

        return modelRepository.Delete(id);
    }

    private static void ValidateRequest(VehicleModelRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Brand) || string.IsNullOrWhiteSpace(request.Name))
            throw new BusinessValidationException("Марка и название модели не могут быть пустыми.");
    }
}