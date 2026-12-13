using System.Text.Json;
using System.Text.Json.Serialization;
using AutoService.Contracts.Dtos;

namespace AutoService.Web.Client.Services;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, UseStringEnumConverter = true)]
[JsonSerializable(typeof(OrderDto))]
[JsonSerializable(typeof(OrderDto[]))]
[JsonSerializable(typeof(CarDto))]
[JsonSerializable(typeof(CarDto[]))]
[JsonSerializable(typeof(ClientDto))]
[JsonSerializable(typeof(ClientDto[]))]
[JsonSerializable(typeof(MechanicDto))]
[JsonSerializable(typeof(MechanicDto[]))]
[JsonSerializable(typeof(WorkTypeDto[]))]
[JsonSerializable(typeof(RepeatVisitDto[]))]
[JsonSerializable(typeof(WorkFrequencyDto[]))]
[JsonSerializable(typeof(OrderCostDto))]
[JsonSerializable(typeof(OrderRequest))]
[JsonSerializable(typeof(ApiProblem))]
internal partial class ApiJsonContext : JsonSerializerContext;

internal sealed record ApiProblem(string? Detail, Dictionary<string, string[]>? Errors);
