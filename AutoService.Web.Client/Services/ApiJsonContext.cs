using System.Text.Json;
using System.Text.Json.Serialization;
using AutoService.Contracts;

namespace AutoService.Web.Client.Services;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(OrderResponse[]))]
[JsonSerializable(typeof(OrderResponse))]
[JsonSerializable(typeof(OrderDatesInput))]
[JsonSerializable(typeof(WorkTypeResponse[]))]
[JsonSerializable(typeof(FrequentWorkTypeResponse[]))]
[JsonSerializable(typeof(RepeatClientResponse[]))]
[JsonSerializable(typeof(OrderCostResponse))]
[JsonSerializable(typeof(CarResponse[]))]
[JsonSerializable(typeof(ClientResponse[]))]
[JsonSerializable(typeof(MechanicResponse[]))]
internal sealed partial class ApiJsonContext : JsonSerializerContext;
