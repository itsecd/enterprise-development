using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using FitnessClub.Contracts.Interfaces;

namespace FitnessClub.DataGenerator.Clients;

public sealed class FitnessClubApiClient(
    IHttpClientFactory httpClientFactory)
{
    private static readonly JsonSerializerOptions _jsonOptions =
        new(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

    public async Task<int[]> GetIdsAsync<TDto>(
        string endpoint,
        CancellationToken cancellationToken = default)
        where TDto : IHasId
    {
        using var httpClient =
            httpClientFactory.CreateClient("FitnessClubApi");

        var entities = await httpClient
            .GetFromJsonAsync<List<TDto>>(
                endpoint,
                _jsonOptions,
                cancellationToken);

        return entities?
            .Select(entity => entity.Id)
            .ToArray()
            ?? [];
    }
}