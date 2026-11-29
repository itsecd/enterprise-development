using TransportCompany.Application.Contracts.Clients;
using TransportCompany.Application.Contracts.Drivers;
using TransportCompany.Application.Contracts.Trips;
using TransportCompany.Application.Contracts.VehicleModels;
using TransportCompany.Application.Contracts.Vehicles;
using TransportCompany.Domain.Models;

namespace TransportCompany.Application.Mapping;

/// <summary>
/// Методы преобразования между сущностями домена и контрактами API
/// </summary>
internal static class MappingExtensions
{
    /// <summary>
    /// Преобразует клиента в контракт ответа
    /// </summary>
    public static ClientResponse ToResponse(this Client client) => new()
    {
        Id = client.Id,
        Name = client.Name,
        DisplayName = client.DisplayName,
        Phone = client.Phone,
        Type = client.Type,
        LegalForm = client.LegalForm
    };

    /// <summary>
    /// Преобразует контракт запроса в клиента
    /// </summary>
    public static Client ToEntity(this ClientRequest request) => new()
    {
        Name = request.Name.Trim(),
        Phone = request.Phone.Trim(),
        Type = request.Type,
        LegalForm = string.IsNullOrWhiteSpace(request.LegalForm) ? null : request.LegalForm.Trim()
    };

    /// <summary>
    /// Обновляет существующего клиента данными из запроса
    /// </summary>
    public static void UpdateFrom(this Client client, ClientRequest request)
    {
        client.Name = request.Name.Trim();
        client.Phone = request.Phone.Trim();
        client.Type = request.Type;
        client.LegalForm = string.IsNullOrWhiteSpace(request.LegalForm) ? null : request.LegalForm.Trim();
    }

    /// <summary>
    /// Преобразует водителя в контракт ответа
    /// </summary>
    public static DriverResponse ToResponse(this Driver driver) => new()
    {
        Id = driver.Id,
        PassportNumber = driver.PassportNumber,
        LastName = driver.LastName,
        FirstName = driver.FirstName,
        Patronymic = driver.Patronymic,
        Experience = driver.Experience,
        LicenseCategory = driver.LicenseCategory
    };

    /// <summary>
    /// Преобразует контракт запроса в водителя
    /// </summary>
    public static Driver ToEntity(this DriverRequest request) => new()
    {
        PassportNumber = request.PassportNumber.Trim(),
        LastName = request.LastName.Trim(),
        FirstName = request.FirstName.Trim(),
        Patronymic = string.IsNullOrWhiteSpace(request.Patronymic) ? null : request.Patronymic.Trim(),
        Experience = request.Experience,
        LicenseCategory = request.LicenseCategory
    };

    /// <summary>
    /// Обновляет существующего водителя данными из запроса
    /// </summary>
    public static void UpdateFrom(this Driver driver, DriverRequest request)
    {
        driver.PassportNumber = request.PassportNumber.Trim();
        driver.LastName = request.LastName.Trim();
        driver.FirstName = request.FirstName.Trim();
        driver.Patronymic = string.IsNullOrWhiteSpace(request.Patronymic) ? null : request.Patronymic.Trim();
        driver.Experience = request.Experience;
        driver.LicenseCategory = request.LicenseCategory;
    }

    /// <summary>
    /// Преобразует модель транспортного средства в контракт ответа
    /// </summary>
    public static VehicleModelResponse ToResponse(this VehicleModel model) => new()
    {
        Id = model.Id,
        Brand = model.Brand,
        Name = model.Name,
        Capacity = model.Capacity,
        RequiredLicenseCategory = model.RequiredLicenseCategory,
        BodyType = model.BodyType,
        BodyVolume = model.BodyVolume
    };

    /// <summary>
    /// Преобразует контракт запроса в модель транспортного средства
    /// </summary>
    public static VehicleModel ToEntity(this VehicleModelRequest request) => new()
    {
        Brand = request.Brand.Trim(),
        Name = request.Name.Trim(),
        Capacity = request.Capacity,
        RequiredLicenseCategory = request.RequiredLicenseCategory,
        BodyType = request.BodyType,
        BodyVolume = request.BodyVolume
    };

    /// <summary>
    /// Обновляет существующую модель транспортного средства данными из запроса
    /// </summary>
    public static void UpdateFrom(this VehicleModel model, VehicleModelRequest request)
    {
        model.Brand = request.Brand.Trim();
        model.Name = request.Name.Trim();
        model.Capacity = request.Capacity;
        model.RequiredLicenseCategory = request.RequiredLicenseCategory;
        model.BodyType = request.BodyType;
        model.BodyVolume = request.BodyVolume;
    }

    /// <summary>
    /// Преобразует транспортное средство в контракт ответа
    /// </summary>
    public static VehicleResponse ToResponse(this Vehicle vehicle) => new()
    {
        Id = vehicle.Id,
        LicensePlate = vehicle.LicensePlate,
        Model = vehicle.Model.ToResponse()
    };

    /// <summary>
    /// Преобразует контракт запроса в транспортное средство
    /// </summary>
    public static Vehicle ToEntity(this VehicleRequest request, VehicleModel model) => new()
    {
        LicensePlate = request.LicensePlate.Trim(),
        Model = model
    };

    /// <summary>
    /// Обновляет существующее транспортное средство данными из запроса
    /// </summary>
    public static void UpdateFrom(this Vehicle vehicle, VehicleRequest request, VehicleModel model)
    {
        vehicle.LicensePlate = request.LicensePlate.Trim();
        vehicle.Model = model;
    }

    /// <summary>
    /// Преобразует рейс в контракт ответа
    /// </summary>
    public static TripResponse ToResponse(this Trip trip) => new()
    {
        Id = trip.Id,
        Driver = trip.Driver.ToResponse(),
        Vehicle = trip.Vehicle.ToResponse(),
        Client = trip.Client.ToResponse(),
        DeparturePoint = trip.DeparturePoint,
        DestinationPoint = trip.DestinationPoint,
        DepartureDate = trip.DepartureDate,
        CargoWeight = trip.CargoWeight,
        Cost = trip.Cost,
        Status = trip.Status,
        IsActive = trip.IsActive
    };

    /// <summary>
    /// Преобразует контракт запроса в рейс
    /// </summary>
    public static Trip ToEntity(
        this TripRequest request,
        Driver driver,
        Vehicle vehicle,
        Client client) => new()
        {
            Driver = driver,
            Vehicle = vehicle,
            Client = client,
            DeparturePoint = request.DeparturePoint.Trim(),
            DestinationPoint = request.DestinationPoint.Trim(),
            DepartureDate = request.DepartureDate,
            CargoWeight = request.CargoWeight,
            Cost = request.Cost,
            Status = request.Status
        };

    /// <summary>
    /// Обновляет существующий рейс данными из запроса
    /// </summary>
    public static void UpdateFrom(
        this Trip trip,
        TripRequest request,
        Driver driver,
        Vehicle vehicle,
        Client client)
    {
        trip.Driver = driver;
        trip.Vehicle = vehicle;
        trip.Client = client;
        trip.DeparturePoint = request.DeparturePoint.Trim();
        trip.DestinationPoint = request.DestinationPoint.Trim();
        trip.DepartureDate = request.DepartureDate;
        trip.CargoWeight = request.CargoWeight;
        trip.Cost = request.Cost;
        trip.Status = request.Status;
    }
}