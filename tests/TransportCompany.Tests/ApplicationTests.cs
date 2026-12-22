using System.ComponentModel.DataAnnotations;
using TransportCompany.Application.Contracts.Clients;
using TransportCompany.Application.Contracts.Drivers;
using TransportCompany.Application.Contracts.Trips;
using TransportCompany.Application.Exceptions;
using TransportCompany.Application.Services;
using TransportCompany.Domain.Models;
using TransportCompany.Domain.Shared.Enums;
using TransportCompany.Infrastructure.Repositories;
using TransportCompany.Infrastructure.Storage;

namespace TransportCompany.Tests;

public class ApplicationTests
{
    private readonly ClientService _clientService;
    private readonly TripService _tripService;
    private readonly AnalyticsService _analyticsService;

    public ApplicationTests()
    {
        var storage = new InMemoryStorage();
        var clientRepository = new InMemoryRepository<Client>(storage);
        var driverRepository = new InMemoryRepository<Driver>(storage);
        var vehicleRepository = new InMemoryRepository<Vehicle>(storage);
        var tripRepository = new InMemoryRepository<Trip>(storage);

        _clientService = new ClientService(clientRepository, tripRepository);
        _tripService = new TripService(tripRepository, driverRepository, vehicleRepository, clientRepository);
        _analyticsService = new AnalyticsService(tripRepository, vehicleRepository);
    }

    [Fact]
    public void TripService_Add_AllowsDriverWithCE_ForVehicleRequiringC()
    {
        var request = new TripRequest
        {
            DriverId = 1,
            VehicleId = 8,
            ClientId = 1,
            DeparturePoint = "Москва",
            DestinationPoint = "Тула",
            DepartureDate = new DateOnly(2026, 4, 1),
            CargoWeight = 4.0,
            Cost = 20_000m,
            Status = TripStatus.Planned
        };

        var created = _tripService.Add(request);

        Assert.True(created.Id > 0);
        Assert.Equal(TripStatus.Planned, created.Status);
    }

    [Fact]
    public void TripService_Add_ThrowsConflict_WhenDriverAlreadyHasPlannedTripOnSameDate()
    {
        var request = new TripRequest
        {
            DriverId = 4,
            VehicleId = 3,
            ClientId = 1,
            DeparturePoint = "Москва",
            DestinationPoint = "Казань",
            DepartureDate = new DateOnly(2026, 3, 1),
            CargoWeight = 10.0,
            Cost = 50_000m,
            Status = TripStatus.Planned
        };

        Assert.Throws<ConflictException>(() => _tripService.Add(request));
    }

    [Fact]
    public void TripService_Add_ThrowsConflict_WhenVehicleAlreadyHasPlannedTripOnSameDate()
    {
        var request = new TripRequest
        {
            DriverId = 1,
            VehicleId = 11,
            ClientId = 1,
            DeparturePoint = "Москва",
            DestinationPoint = "Тверь",
            DepartureDate = new DateOnly(2026, 3, 1),
            CargoWeight = 10.0,
            Cost = 40_000m,
            Status = TripStatus.Planned
        };

        Assert.Throws<ConflictException>(() => _tripService.Add(request));
    }

    [Fact]
    public void TripService_Add_ThrowsBusinessValidation_WhenStatusIsCompleted()
    {
        var request = new TripRequest
        {
            DriverId = 1,
            VehicleId = 3,
            ClientId = 1,
            DeparturePoint = "Москва",
            DestinationPoint = "Тверь",
            DepartureDate = new DateOnly(2026, 4, 2),
            CargoWeight = 10.0,
            Cost = 40_000m,
            Status = TripStatus.Completed
        };

        Assert.Throws<BusinessValidationException>(() => _tripService.Add(request));
    }

    [Fact]
    public void TripService_Update_AllowsCompletingActiveTrip()
    {
        var request = new TripRequest
        {
            DriverId = 8,
            VehicleId = 1,
            ClientId = 10,
            DeparturePoint = "Москва",
            DestinationPoint = "Тверь",
            DepartureDate = new DateOnly(2026, 2, 25),
            CargoWeight = 1.2,
            Cost = 30_000m,
            Status = TripStatus.Completed
        };

        var updated = _tripService.Update(21, request);
        var trip = _tripService.GetById(21);

        Assert.True(updated);
        Assert.NotNull(trip);
        Assert.Equal(TripStatus.Completed, trip.Status);
        Assert.False(trip.IsActive);
    }

    [Fact]
    public void TripService_Update_ThrowsConflict_WhenChangingCompletedTripStatus()
    {
        var request = new TripRequest
        {
            DriverId = 1,
            VehicleId = 3,
            ClientId = 1,
            DeparturePoint = "Москва",
            DestinationPoint = "Санкт-Петербург",
            DepartureDate = new DateOnly(2026, 1, 10),
            CargoWeight = 18.0,
            Cost = 120_000m,
            Status = TripStatus.Planned
        };

        Assert.Throws<ConflictException>(() => _tripService.Update(1, request));
    }

    [Fact]
    public void ClientService_Update_PreservesReferenceInExistingTrips()
    {
        var request = new ClientRequest
        {
            Name = "Новая Ромашка",
            Phone = "+7 900 000-00-01",
            Type = ClientType.LegalPerson,
            LegalForm = "АО"
        };

        var updated = _clientService.Update(1, request);
        var trip = _tripService.GetById(1);

        Assert.True(updated);
        Assert.NotNull(trip);
        Assert.Equal("АО «Новая Ромашка»", trip.Client.DisplayName);
    }

    [Fact]
    public void AnalyticsService_GetClientsByVehicleModel_ReturnsExpectedOrder()
    {
        var clients = _analyticsService.GetClientsByVehicleModel(2);

        Assert.Equal(new[] { 2, 3, 1 }, clients.Select(client => client.Id));
    }

    [Theory]
    [InlineData("4501 123456", true)]
    [InlineData("4501123456", false)]
    [InlineData("450 123456", false)]
    [InlineData("abcd 123456", false)]
    [InlineData(" 4501 123456 ", false)]
    public void DriverRequest_PassportValidation_WorksCorrectly(string passportNumber, bool expectedIsValid)
    {
        var request = new DriverRequest
        {
            PassportNumber = passportNumber,
            LastName = "Иванов",
            FirstName = "Иван",
            Experience = 5,
            LicenseCategory = LicenseCategory.C
        };

        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true);

        Assert.Equal(expectedIsValid, isValid);
    }
}