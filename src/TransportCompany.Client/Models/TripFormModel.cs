using System.ComponentModel.DataAnnotations;
using TransportCompany.Contracts.Dto;
using TransportCompany.Domain.Enums;

namespace TransportCompany.Client.Models;

public sealed class TripFormModel
{
    [Range(1, int.MaxValue)]
    public int DriverId { get; set; }

    [Range(1, int.MaxValue)]
    public int VehicleId { get; set; }

    [Range(1, int.MaxValue)]
    public int ClientId { get; set; }

    [Required, MaxLength(100)]
    public string Origin { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Destination { get; set; } = string.Empty;

    public DateTime Date { get; set; } = DateTime.Today;

    [Range(0.1, 100)]
    public double CargoWeight { get; set; } = 1;

    [Range(0, 10000000)]
    public decimal TransportationCost { get; set; }

    public TripStatus Status { get; set; } = TripStatus.Planned;

    public TripEditDto ToDto() => new()
    {
        DriverId = DriverId,
        VehicleId = VehicleId,
        ClientId = ClientId,
        Origin = Origin,
        Destination = Destination,
        Date = Date,
        CargoWeight = CargoWeight,
        TransportationCost = TransportationCost,
        Status = Status
    };
}
