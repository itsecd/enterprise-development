using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using VetClinic.Application.Contracts.Appointments;
using VetClinic.Application.Contracts.Breeds;
using VetClinic.Application.Contracts.Owners;
using VetClinic.Application.Contracts.Pets;
using VetClinic.Application.Contracts.Services;
using VetClinic.Application.Contracts.Vets;

namespace VetClinic.Wasm.Services;

/// <summary>
/// Типизированный клиент-обёртка для взаимодействия с REST API ветеринарной клиники.
/// </summary>
/// <param name="httpClient">Настройки http клиента</param>
public class VetClinicApiClient(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    // === Питомцы (Pets) ===
    public async Task<List<PetDto>> GetPetsAsync(CancellationToken ct = default) =>
        await httpClient.GetFromJsonAsync<List<PetDto>>("api/Pet", _jsonOptions, ct) ?? [];

    public async Task CreatePetAsync(PetCreateUpdateDto dto, CancellationToken ct = default)
    {
        var response = await httpClient.PostAsJsonAsync("api/Pet", dto, _jsonOptions, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdatePetAsync(int id, PetCreateUpdateDto dto, CancellationToken ct = default)
    {
        var response = await httpClient.PutAsJsonAsync($"api/Pet/{id}", dto, _jsonOptions, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeletePetAsync(int id, CancellationToken ct = default)
    {
        var response = await httpClient.DeleteAsync($"api/Pet/{id}", ct);
        response.EnsureSuccessStatusCode();
    }

    // === Приёмные листы (Appointments) ===
    public async Task<List<AppointmentDto>> GetAppointmentsAsync(CancellationToken ct = default) =>
        await httpClient.GetFromJsonAsync<List<AppointmentDto>>("api/Appointment", _jsonOptions, ct) ?? [];

    public async Task CreateAppointmentAsync(AppointmentCreateUpdateDto dto, CancellationToken ct = default)
    {
        var response = await httpClient.PostAsJsonAsync("api/Appointment", dto, _jsonOptions, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateAppointmentAsync(int id, AppointmentCreateUpdateDto dto, CancellationToken ct = default)
    {
        var response = await httpClient.PutAsJsonAsync($"api/Appointment/{id}", dto, _jsonOptions, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAppointmentAsync(int id, CancellationToken ct = default)
    {
        var response = await httpClient.DeleteAsync($"api/Appointment/{id}", ct);
        response.EnsureSuccessStatusCode();
    }

    // === Справочники (Owners, Vets, Services, Breeds) ===
    public async Task<List<OwnerDto>> GetOwnersAsync(CancellationToken ct = default) =>
        await httpClient.GetFromJsonAsync<List<OwnerDto>>("api/Owner", _jsonOptions, ct) ?? [];

    public async Task<List<VetDto>> GetVetsAsync(CancellationToken ct = default) =>
        await httpClient.GetFromJsonAsync<List<VetDto>>("api/Vet", _jsonOptions, ct) ?? [];

    public async Task<List<ServiceDto>> GetServicesAsync(CancellationToken ct = default) =>
        await httpClient.GetFromJsonAsync<List<ServiceDto>>("api/Service", _jsonOptions, ct) ?? [];

    public async Task<List<BreedDto>> GetBreedsAsync(CancellationToken ct = default) =>
        await httpClient.GetFromJsonAsync<List<BreedDto>>("api/Breed", _jsonOptions, ct) ?? [];



    // === Генерация данных через NATS ===
    public async Task TriggerNatsGenerationAsync(int count, CancellationToken ct = default)
    {
        var response = await httpClient.PostAsync($"api/Generator/appointments?count={count}", null, ct);
        response.EnsureSuccessStatusCode();
    }
}

