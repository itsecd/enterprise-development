using System.Text.Json;
using System.Text.Json.Serialization;

namespace FitnessClub.Integration.Tests.Infrastructure;

/// <summary>
/// Содержит настройки JSON, соответствующие сериализации API.
/// </summary>
public static class TestJson
{
    /// <summary>
    /// Настройки веб-JSON с представлением перечислений строками.
    /// </summary>
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };
}
