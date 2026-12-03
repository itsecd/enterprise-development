using System.Net.Http.Json;

namespace DryCleaner.Client.Services;

/// <summary>
/// Сервис взаимодействия с CRUD-эндпоинтами REST API
/// </summary>
/// <param name="http">HTTP-клиент</param>
public class CrudApiService(HttpClient http)
{
    /// <summary>
    /// Получение всех записей
    /// </summary>
    public async Task<List<TDto>> GetAllAsync<TDto>(string resource)
    {
        return await http.GetFromJsonAsync<List<TDto>>(
            $"api/{resource}") ?? [];
    }

    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task CreateAsync<TDto>(string resource, TDto dto)
    {
        using var response = await http.PostAsJsonAsync(
            $"api/{resource}", dto);

        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task UpdateAsync<TDto>(
        string resource, int id, TDto dto)
    {
        using var response = await http.PutAsJsonAsync(
            $"api/{resource}/{id}", dto);

        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Удаление записи
    /// </summary>
    public async Task DeleteAsync(string resource, int id)
    {
        using var response = await http.DeleteAsync(
            $"api/{resource}/{id}");

        response.EnsureSuccessStatusCode();
    }
}