using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using FitnessClub.Contracts.Dto;

namespace FitnessClub.Client;

internal sealed record ApiProblem(string? Title, string? Detail, Dictionary<string, string[]>? Errors);

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, UseStringEnumConverter = true)]
[JsonSerializable(typeof(ApiProblem))]
[JsonSerializable(typeof(ClientDto[]))]
[JsonSerializable(typeof(TrainerDto[]))]
[JsonSerializable(typeof(SpecializationDto[]))]
[JsonSerializable(typeof(BookingDto[]))]
[JsonSerializable(typeof(PopularTrainerDto[]))]
[JsonSerializable(typeof(HallAvailabilityDto))]
[JsonSerializable(typeof(UpsertClientDto))]
[JsonSerializable(typeof(UpsertTrainerDto))]
[JsonSerializable(typeof(UpsertSpecializationDto))]
[JsonSerializable(typeof(UpsertBookingDto))]
[JsonSerializable(typeof(string[]))]
[JsonSerializable(typeof(bool))]
internal partial class ClubJson : JsonSerializerContext;

/// <summary>
/// Обёртка над HTTP API фитнес-клуба: клиент ходит по относительным адресам
/// <c>api/...</c>, которые ClientHost проксирует на REST-сервер.
/// </summary>
internal sealed class ClubApi(HttpClient http)
{
    public async Task<T> ReadAsync<T>(string path, JsonTypeInfo<T> type)
    {
        using var response = await http.GetAsync($"api/{path}");
        await CheckResponseAsync(response);
        return await response.Content.ReadFromJsonAsync(type)
            ?? throw new JsonException("Empty API response.");
    }

    public async Task SaveAsync<T>(string resource, Guid? id, T model, JsonTypeInfo<T> type)
    {
        using var response = id.HasValue
            ? await http.PutAsJsonAsync($"api/{resource}/{id}", model, type)
            : await http.PostAsJsonAsync($"api/{resource}", model, type);
        await CheckResponseAsync(response);
    }

    public async Task DeleteAsync(string resource, Guid id)
    {
        using var response = await http.DeleteAsync($"api/{resource}/{id}");
        await CheckResponseAsync(response);
    }

    private static async Task CheckResponseAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        // Ошибки валидации [ApiController] приходят с Content-Type application/json
        // (контроллеры помечены [Produces("application/json")]), а ошибки из
        // ExceptionHandlingMiddleware — с application/problem+json. Разбираем оба
        // формата, чтобы показывать текст ошибки, а не только код статуса.
        string? detail = null;
        if (response.Content.Headers.ContentType?.MediaType is "application/problem+json" or "application/json")
        {
            try
            {
                var problem = await response.Content.ReadFromJsonAsync(ClubJson.Default.ApiProblem);
                detail = problem?.Errors is { Count: > 0 } errors
                    ? string.Join(" ", errors.Values.SelectMany(values => values))
                    : problem?.Detail ?? problem?.Title;
            }
            catch (JsonException)
            {
                // Тело не похоже на ProblemDetails — останется общий текст ошибки.
            }
        }

        throw new HttpRequestException(detail ?? $"Сервер вернул ошибку {(int)response.StatusCode}.",
            null, response.StatusCode);
    }
}
