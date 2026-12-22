using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace AutoService.Web.Client.Services;

internal static class ApiResponse
{
    public static async Task<T> ReadAsync<T>(
        HttpResponseMessage response, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken) where T : class
    {
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync(typeInfo, cancellationToken)
            ?? throw new HttpRequestException("API вернул пустой ответ.");
    }

    public static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = $"API вернул HTTP {(int)response.StatusCode}.";
        try
        {
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var problem = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            message = ReadProblemMessage(problem.RootElement) ?? message;
        }
        catch (JsonException)
        {
            // Посредник или сервер может вернуть ошибку без JSON.
        }

        throw new HttpRequestException(message, inner: null, response.StatusCode);
    }

    private static string? ReadProblemMessage(JsonElement problem)
    {
        if (problem.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        if (problem.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
        {
            var messages = errors.EnumerateObject()
                .Where(field => field.Value.ValueKind == JsonValueKind.Array)
                .SelectMany(field => field.Value.EnumerateArray())
                .Where(value => value.ValueKind == JsonValueKind.String)
                .Select(value => value.GetString())
                .Where(message => !string.IsNullOrWhiteSpace(message));
            var validation = string.Join(" ", messages);
            if (validation.Length > 0)
            {
                return validation;
            }
        }

        if (problem.TryGetProperty("detail", out var detail) && detail.ValueKind == JsonValueKind.String)
        {
            var message = detail.GetString();
            return string.IsNullOrWhiteSpace(message) ? null : message;
        }

        return null;
    }
}
