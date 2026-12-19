using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using AutoService.Contracts.Dto;

namespace AutoService.Generator.ReferenceData;

/// <summary>
/// Загружает из API автомобили, механиков и виды работ.
/// Генератор ссылается только на записи, которые есть на сервере
/// </summary>
/// <param name="httpClient">HTTP-клиент с адресом API</param>
public class ReferenceDataClient(HttpClient httpClient)
{
    /// <summary>
    /// Настройки JSON как у API: специализации передаются названиями
    /// </summary>
    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>
    /// Загружает текущие автомобили, механиков и виды работ
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    public async Task<ReferenceDataSnapshot> LoadAsync(CancellationToken cancellationToken)
    {
        var cars = await GetListAsync<CarDto>("api/cars", cancellationToken);
        var mechanics = await GetListAsync<MechanicDto>("api/mechanics", cancellationToken);
        var workTypes = await GetListAsync<WorkTypeDto>("api/work-types", cancellationToken);

        return new ReferenceDataSnapshot(cars, mechanics, workTypes);
    }

    /// <summary>
    /// Загружает список записей
    /// </summary>
    /// <typeparam name="T">Тип DTO</typeparam>
    /// <param name="path">Путь эндпоинта</param>
    /// <param name="cancellationToken">Токен отмены</param>
    private async Task<IReadOnlyList<T>> GetListAsync<T>(string path, CancellationToken cancellationToken)
    {
        var items = await httpClient.GetFromJsonAsync<List<T>>(path, _jsonOptions, cancellationToken);
        return items ?? [];
    }
}
