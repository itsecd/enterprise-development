using System.Text.Json;
using System.Text.Json.Serialization;

namespace VetClinic.Contracts.Messages;

/// <summary>
/// Единые настройки JSON для генератора и консьюмера
/// </summary>
public static class ContractSerialization
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };
}
