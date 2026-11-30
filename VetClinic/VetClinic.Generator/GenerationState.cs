using System.Text.Json;
using VetClinic.Contracts.Messages;

namespace VetClinic.Generator;

/// <summary>
/// Последний контракт генератора и отметка о подтверждении от Kafka
/// </summary>
/// <param name="Contract">Контракт со слотом и идентификатором для повторной отправки</param>
/// <param name="Published">Kafka подтвердила публикацию</param>
internal sealed record GenerationState(AppointmentContract Contract, bool Published)
{
    public static async Task<GenerationState?> LoadAsync(string path, CancellationToken cancellationToken)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        await using var file = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<GenerationState>(file, JsonSerializerOptions.Web, cancellationToken)
            ?? throw new InvalidDataException("Не удалось прочитать состояние генератора");
    }

    public async Task SaveAsync(string path, CancellationToken cancellationToken)
    {
        var temporaryPath = path + ".tmp";
        await using (var file = File.Create(temporaryPath))
        {
            await JsonSerializer.SerializeAsync(file, this, JsonSerializerOptions.Web, cancellationToken);
            file.Flush(flushToDisk: true);
        }

        File.Move(temporaryPath, path, overwrite: true);
    }
}
