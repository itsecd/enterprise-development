using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Polly;

namespace FitnessClub.DataGenerator.Clients;

public sealed record BookingIds(int[] Clients, int[] Trainers, int[] Halls);

public sealed class FitnessClubApiClient(
    IHttpClientFactory httpClientFactory,
    IMemoryCache cache,
    ILogger<FitnessClubApiClient> logger)
{
    private sealed record Reference(int Id);

    public async Task<BookingIds?> TryGetIdsAsync(CancellationToken token)
    {
        if (cache.TryGetValue<BookingIds>(typeof(BookingIds), out var cached))
            return cached;

        try
        {
            using var client = httpClientFactory.CreateClient("FitnessClubApi");
            var clients = ReadIdsAsync(client, "api/clients", token);
            var trainers = ReadIdsAsync(client, "api/trainers", token);
            var halls = ReadIdsAsync(client, "api/halls", token);
            await Task.WhenAll(clients, trainers, halls);

            var ids = new BookingIds(await clients, await trainers, await halls);
            if (ids.Clients.Length == 0 || ids.Trainers.Length == 0 || ids.Halls.Length == 0)
            {
                logger.LogWarning("Для генерации нужны клиенты, тренеры и залы");
                return null;
            }

            return cache.Set(typeof(BookingIds), ids, TimeSpan.FromMinutes(1));
        }
        catch (Exception exception) when (!token.IsCancellationRequested &&
            exception is HttpRequestException or JsonException or ExecutionRejectedException or OperationCanceledException)
        {
            logger.LogWarning(exception, "Не удалось обновить справочники из API");
            return null;
        }
    }

    private static async Task<int[]> ReadIdsAsync(HttpClient client, string route, CancellationToken token)
    {
        var items = await client.GetFromJsonAsync<Reference[]>(route, token);
        return items?.Select(item => item.Id).ToArray() ?? [];
    }
}
