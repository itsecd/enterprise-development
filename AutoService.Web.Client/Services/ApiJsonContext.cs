using System.Text.Json;
using System.Text.Json.Serialization;
using AutoService.Contracts;

namespace AutoService.Web.Client.Services;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(OrderResponse[]))]
[JsonSerializable(typeof(CarResponse[]))]
[JsonSerializable(typeof(ClientResponse[]))]
[JsonSerializable(typeof(MechanicResponse[]))]
internal sealed partial class ApiJsonContext : JsonSerializerContext;
