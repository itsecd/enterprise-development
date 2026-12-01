using System.Net;
using System.Net.Http.Json;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Integration.Tests.Infrastructure;
using Xunit;

namespace FitnessClub.Integration.Tests.Entities;

/// <summary>
/// Проверяет CRUD-операции, валидацию и уникальность паспортных данных клиентов
/// </summary>
public class ClientEndpointsTests(ApiFixture fixture) : ApiTestBase(fixture)
{
    /// <summary>
    /// Созданный клиент получает идентификатор и возвращается из базы с исходными данными
    /// </summary>
    [Fact]
    public async Task Create_WithValidData_ShouldPersistClient()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var payload = TestData.CreateClient();
        // Act
        var created = await CreateAsync<ClientDto>("clients", payload, cancellationToken);
        var persisted = await GetByIdAsync<ClientDto>("clients", created.Id, cancellationToken);
        // Assert
        Assert.Equal(created.Id, persisted.Id);
        Assert.Equal(payload.FullName, persisted.FullName);
        Assert.Equal(payload.PassportNumber, persisted.PassportNumber);
        Assert.Equal(payload.SubscriptionEnd, persisted.SubscriptionEnd);
    }

    /// <summary>
    /// Номер паспорта без обязательного пробела отклоняется со статусом 400
    /// </summary>
    [Fact]
    public async Task Create_WithInvalidPassport_ShouldReturnBadRequest()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var payload = TestData.CreateClient() with { PassportNumber = "1234567890" };
        // Act
        using var response = await PostAsync("clients", payload, cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.BadRequest, cancellationToken);
    }

    /// <summary>
    /// Создание клиента с паспортом существующего человека возвращает 409
    /// </summary>
    [Fact]
    public async Task Create_WithExistingPassport_ShouldReturnConflict()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var clients = await GetAllAsync<ClientDto>("clients", cancellationToken);
        var payload = TestData.CreateClient() with { PassportNumber = clients[0].PassportNumber };
        // Act
        using var response = await PostAsync("clients", payload, cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.Conflict, cancellationToken);
    }

    /// <summary>
    /// Клиент может изменить имя, сохранив собственный паспортный номер без ложного конфликта
    /// </summary>
    [Fact]
    public async Task Update_WithItsOwnPassport_ShouldPersistChanges()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var original = TestData.CreateClient();
        var created = await CreateAsync<ClientDto>("clients", original, cancellationToken);
        var updated = original with { FullName = $"Изменённое имя {Guid.NewGuid():N}" };
        // Act
        using var response = await PutAsync("clients", created.Id, updated, cancellationToken);
        var result = await response.Content.ReadFromJsonAsync<ClientDto>(TestJson.Options, cancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(updated.FullName, result.FullName);
        Assert.Equal(original.PassportNumber, result.PassportNumber);
        var persisted = await GetByIdAsync<ClientDto>("clients", created.Id, cancellationToken);
        Assert.Equal(updated.FullName, persisted.FullName);
    }

    /// <summary>
    /// Присвоение паспорта другого человека возвращает 409 и сохраняет прежний номер клиента
    /// </summary>
    [Fact]
    public async Task Update_WithAnotherPersonsPassport_ShouldReturnConflictAndPreserveOriginal()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var clients = await GetAllAsync<ClientDto>("clients", cancellationToken);
        var otherPassport = clients[0].PassportNumber;
        var original = TestData.CreateClient();
        var created = await CreateAsync<ClientDto>("clients", original, cancellationToken);
        var updated = original with { PassportNumber = otherPassport };
        // Act
        using var response = await PutAsync("clients", created.Id, updated, cancellationToken);
        var persisted = await GetByIdAsync<ClientDto>("clients", created.Id, cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.Conflict, cancellationToken);
        Assert.Equal(original.PassportNumber, persisted.PassportNumber);
        Assert.Equal(original.FullName, persisted.FullName);
    }

    /// <summary>
    /// Клиент с бронированиями не удаляется, а API возвращает 409
    /// </summary>
    [Fact]
    public async Task Delete_WithBookings_ShouldReturnConflictAndKeepClient()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var bookings = await GetAllAsync<BookingDto>("bookings", cancellationToken);
        var clientId = bookings[0].ClientId;
        // Act
        using var response = await DeleteAsync("clients", clientId, cancellationToken);
        var persisted = await GetByIdAsync<ClientDto>("clients", clientId, cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.Conflict, cancellationToken);
        Assert.Equal(clientId, persisted.Id);
    }
}
