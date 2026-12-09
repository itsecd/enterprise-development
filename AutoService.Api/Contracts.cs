using System.ComponentModel.DataAnnotations;
using AutoService.Domain;

namespace AutoService.Api;

internal sealed record ClientInput(
    [property: Required, StringLength(150)] string FullName,
    [property: StringLength(32)] string? Phone);

internal sealed record ClientResponse(int Id, string FullName, string? Phone);

internal sealed record MechanicInput(
    [property: Required, StringLength(32)] string PassportNumber,
    [property: Required, StringLength(150)] string FullName,
    [property: EnumDataType(typeof(Specialization))] Specialization Specialization,
    [property: Range(0, 80)] int Experience);

internal sealed record MechanicResponse(
    int Id, string PassportNumber, string FullName, Specialization Specialization, int Experience);

internal sealed record WorkTypeInput(
    [property: Required, StringLength(150)] string Name,
    [property: EnumDataType(typeof(Specialization))] Specialization Category,
    [property: Range(typeof(decimal), "0", "9999999999.99")] decimal Cost,
    [property: Range(1, 1439)] int DurationMinutes);

internal sealed record WorkTypeResponse(int Id, string Name, Specialization Category, decimal Cost, int DurationMinutes);

internal sealed record CreateCarInput(
    [property: Range(1, int.MaxValue)] int ClientId,
    [property: Required, StringLength(16)] string GovNumber,
    [property: Required, StringLength(80)] string Brand,
    [property: Required, StringLength(80)] string Model,
    [property: Range(1886, 2100)] int Year);

internal sealed record UpdateCarInput(
    [property: Required, StringLength(16)] string GovNumber,
    [property: Required, StringLength(80)] string Brand,
    [property: Required, StringLength(80)] string Model,
    [property: Range(1886, 2100)] int Year);

internal sealed record CarResponse(int Id, int ClientId, string GovNumber, string Brand, string Model, int Year);

internal sealed record OrderInput(
    [property: Range(1, int.MaxValue)] int CarId,
    [property: Range(1, int.MaxValue)] int ClientId,
    [property: Range(1, int.MaxValue)] int MechanicId,
    [property: Required, MinLength(1)] int[] WorkTypeIds,
    DateTimeOffset ReceiptDate,
    DateTimeOffset? IssueDate);

internal sealed record OrderResponse(
    int Id, int CarId, int ClientId, int MechanicId, int[] WorkTypeIds, DateTimeOffset ReceiptDate, DateTimeOffset? IssueDate);

internal sealed record RepeatClientResponse(int ClientId, string FullName, int OrderCount);

internal sealed record OrderCostResponse(int OrderId, decimal TotalCost);

internal sealed record FrequentWorkTypeResponse(
    int Id, string Name, Specialization Category, decimal Cost, int DurationMinutes, int OrderCount);
