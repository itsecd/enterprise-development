using TransportCompany.Application.Contracts.Drivers;
using TransportCompany.Application.Exceptions;
using TransportCompany.Application.Mapping;
using TransportCompany.Domain.Models;
using TransportCompany.Domain.Repositories;

namespace TransportCompany.Application.Services;

/// <summary>
/// Сервис для выполнения CRUD-операций с водителями
/// </summary>
public class DriverService(
    IRepository<Driver> driverRepository,
    IRepository<Trip> tripRepository)
    : ICrudService<DriverRequest, DriverResponse>
{
    /// <inheritdoc />
    public IReadOnlyList<DriverResponse> GetAll() =>
        driverRepository.GetAll().Select(driver => driver.ToResponse()).ToList();

    /// <inheritdoc />
    public DriverResponse? GetById(int id) =>
        driverRepository.GetById(id)?.ToResponse();

    /// <inheritdoc />
    public DriverResponse Add(DriverRequest request)
    {
        ValidateRequest(request, currentDriverId: null);
        return driverRepository.Add(request.ToEntity()).ToResponse();
    }

    /// <inheritdoc />
    public bool Update(int id, DriverRequest request)
    {
        var existing = driverRepository.GetById(id);
        if (existing is null)
            return false;

        ValidateRequest(request, id);

        var incompatibleTrip = tripRepository.GetAll().FirstOrDefault(trip =>
            trip.Driver.Id == id &&
            !TripService.HasCompatibleLicense(request.LicenseCategory, trip.Vehicle.Model.RequiredLicenseCategory));

        if (incompatibleTrip is not null)
        {
            throw new ConflictException(
                $"Нельзя изменить категорию прав на {request.LicenseCategory}: водитель назначен на рейс {incompatibleTrip.Id}, требующий {incompatibleTrip.Vehicle.Model.RequiredLicenseCategory}.");
        }

        existing.UpdateFrom(request);
        return driverRepository.Update(id, existing);
    }

    /// <inheritdoc />
    public bool Delete(int id)
    {
        if (driverRepository.GetById(id) is null)
            return false;

        if (tripRepository.GetAll().Any(trip => trip.Driver.Id == id))
            throw new ConflictException($"Невозможно удалить водителя с идентификатором {id}, так как он участвует в рейсах.");

        return driverRepository.Delete(id);
    }

    private void ValidateRequest(DriverRequest request, int? currentDriverId)
    {
        if (string.IsNullOrWhiteSpace(request.PassportNumber))
            throw new BusinessValidationException("Номер паспорта не может быть пустым.");

        if (string.IsNullOrWhiteSpace(request.LastName) || string.IsNullOrWhiteSpace(request.FirstName))
            throw new BusinessValidationException("Фамилия и имя водителя не могут быть пустыми.");

        var normalizedPassport = request.PassportNumber.Trim();
        var duplicateExists = driverRepository.GetAll().Any(driver =>
            driver.Id != currentDriverId &&
            string.Equals(driver.PassportNumber, normalizedPassport, StringComparison.OrdinalIgnoreCase));

        if (duplicateExists)
            throw new ConflictException($"Водитель с номером паспорта «{normalizedPassport}» уже существует.");
    }
}