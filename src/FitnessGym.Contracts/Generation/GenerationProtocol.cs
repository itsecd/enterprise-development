using System.Text.Json;
using System.Text.Json.Serialization;

namespace FitnessGym.Contracts.Generation;

/// <summary>
/// Имя очереди и формат JSON, общие для независимых отправителя и получателя.
/// </summary>
public static class GenerationProtocol
{
    public const string DefaultQueueName = "fitnessgym.generated.v1";
    public const int MaxItemsPerCollection = 1000;
    public const int MaxMessageBytes = 1024 * 1024;

    public static JsonSerializerOptions JsonOptions { get; } = CreateJsonOptions();

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
        options.MakeReadOnly(populateMissingResolver: true);
        return options;
    }
}
