using System.Net.Http.Json;
using System.Text.Json.Serialization.Metadata;

namespace AutoService.Web.Client.Services;

internal sealed class CrudApi<TResponse, TCreate, TUpdate>(
    HttpClient http, string path, JsonTypeInfo<TResponse> itemType, JsonTypeInfo<TResponse[]> listType,
    JsonTypeInfo<TCreate> createType, JsonTypeInfo<TUpdate> updateType) where TResponse : class
{
    public async Task<TResponse[]> ListAsync(CancellationToken cancellationToken = default)
    {
        using var response = await http.GetAsync(path, cancellationToken);
        return await ApiResponse.ReadAsync(response, listType, cancellationToken);
    }

    public async Task<TResponse> GetAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await http.GetAsync($"{path}/{id}", cancellationToken);
        return await ApiResponse.ReadAsync(response, itemType, cancellationToken);
    }

    public async Task<TResponse> CreateAsync(TCreate input, CancellationToken cancellationToken = default)
    {
        using var response = await http.PostAsJsonAsync(path, input, createType, cancellationToken);
        return await ApiResponse.ReadAsync(response, itemType, cancellationToken);
    }

    public async Task UpdateAsync(int id, TUpdate input, CancellationToken cancellationToken = default)
    {
        using var response = await http.PutAsJsonAsync($"{path}/{id}", input, updateType, cancellationToken);
        await ApiResponse.EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await http.DeleteAsync($"{path}/{id}", cancellationToken);
        await ApiResponse.EnsureSuccessAsync(response, cancellationToken);
    }
}
