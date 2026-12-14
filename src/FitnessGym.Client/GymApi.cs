using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using FitnessGym.Contracts.Dto;

namespace FitnessGym.Client;

internal sealed record ApiProblem(string? Detail, Dictionary<string, string[]>? Errors);

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, UseStringEnumConverter = true)]
[JsonSerializable(typeof(ApiProblem))]
[JsonSerializable(typeof(ClientDto[]))]
[JsonSerializable(typeof(TrainerDto[]))]
[JsonSerializable(typeof(SpecializationDto[]))]
[JsonSerializable(typeof(TrainingSessionDto[]))]
[JsonSerializable(typeof(UpsertClientDto))]
[JsonSerializable(typeof(UpsertTrainerDto))]
[JsonSerializable(typeof(UpsertSpecializationDto))]
[JsonSerializable(typeof(UpsertTrainingSessionDto))]
[JsonSerializable(typeof(string[]))]
[JsonSerializable(typeof(bool))]
internal partial class GymJson : JsonSerializerContext;

internal sealed class GymApi(HttpClient http)
{
    public async Task<T> ReadAsync<T>(string path, JsonTypeInfo<T> type)
    {
        using var response = await http.GetAsync($"api/{path}");
        await CheckResponseAsync(response);
        return await response.Content.ReadFromJsonAsync(type)
            ?? throw new JsonException("Empty API response.");
    }

    public async Task SaveAsync<T>(string resource, int? id, T model, JsonTypeInfo<T> type)
    {
        using var response = id.HasValue
            ? await http.PutAsJsonAsync($"api/{resource}/{id}", model, type)
            : await http.PostAsJsonAsync($"api/{resource}", model, type);
        await CheckResponseAsync(response);
    }

    public async Task DeleteAsync(string resource, int id)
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

        string? detail = null;
        if (response.Content.Headers.ContentType?.MediaType == "application/problem+json")
        {
            var problem = await response.Content.ReadFromJsonAsync(GymJson.Default.ApiProblem);
            detail = problem?.Errors is { Count: > 0 } errors
                ? string.Join(" ", errors.Values.SelectMany(values => values))
                : problem?.Detail;
        }

        throw new HttpRequestException(detail ?? $"Сервер вернул ошибку {(int)response.StatusCode}.",
            null, response.StatusCode);
    }
}
