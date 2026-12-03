using System.Net;
using System.Net.Http.Json;
using FitnessClub.Contracts.Dtos.Edit;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Integration.Tests.Infrastructure;
using Xunit;

namespace FitnessClub.Integration.Tests.Entities;

/// <summary>
/// Проверяет создание, изменение и удаление залов через API с реальной базой данных
/// </summary>
public class HallEndpointsTests(ApiFixture fixture) : ApiTestBase(fixture)
{
    /// <summary>
    /// Зал проходит полный жизненный цикл, а изменённое название сохраняется в базе данных
    /// </summary>
    [Fact]
    public async Task Hall_ShouldSupportCreateUpdateAndDelete()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var original = TestData.CreateHall();
        // Act
        var created = await CreateAsync<HallDto>("halls", original, cancellationToken);
        var updated = original with { Name = $"Изменённый зал {Guid.NewGuid():N}" };
        using var updateResponse = await PutAsync("halls", created.Id, updated, cancellationToken);
        var updatedHall = await updateResponse.Content.ReadFromJsonAsync<HallDto>(
            TestJson.Options,
            cancellationToken);
        var persisted = await GetByIdAsync<HallDto>("halls", created.Id, cancellationToken);
        using var deleteResponse = await DeleteAsync("halls", created.Id, cancellationToken);
        using var getDeletedResponse = await Client.GetAsync($"/api/halls/{created.Id}", cancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        Assert.NotNull(updatedHall);
        Assert.Equal(updated.Name, updatedHall.Name);
        Assert.Equal(updated.Name, persisted.Name);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        await AssertProblemStatusAsync(getDeletedResponse, HttpStatusCode.NotFound, cancellationToken);
    }

    /// <summary>
    /// Создание зала с уже занятым названием возвращает 409
    /// </summary>
    [Fact]
    public async Task Create_WithExistingName_ShouldReturnConflict()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        // Act
        using var response = await PostAsync("halls", new HallEditDto { Name = "Зал бокса" }, cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.Conflict, cancellationToken);
    }

    /// <summary>
    /// Попытка присвоить залу занятое название возвращает 409 и не меняет исходные данные
    /// </summary>
    [Fact]
    public async Task Update_WithExistingName_ShouldReturnConflictAndPreserveOriginal()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var original = TestData.CreateHall();
        var created = await CreateAsync<HallDto>("halls", original, cancellationToken);
        // Act
        using var response = await PutAsync(
            "halls",
            created.Id,
            new HallEditDto { Name = "Зал бокса" },
            cancellationToken);
        var persisted = await GetByIdAsync<HallDto>("halls", created.Id, cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.Conflict, cancellationToken);
        Assert.Equal(original.Name, persisted.Name);
    }

    /// <summary>
    /// Обновление несуществующего зала возвращает Problem Details со статусом 404
    /// </summary>
    [Fact]
    public async Task Update_WhenHallDoesNotExist_ShouldReturnNotFound()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        // Act
        using var response = await PutAsync(
            "halls",
            int.MaxValue,
            TestData.CreateHall(),
            cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.NotFound, cancellationToken);
    }

    /// <summary>
    /// Зал с существующими бронированиями нельзя удалить, и он остаётся доступен после отказа
    /// </summary>
    [Fact]
    public async Task Delete_WithBookings_ShouldReturnConflictAndKeepHall()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        // Act
        using var response = await DeleteAsync("halls", TestData.CrossFitHallId, cancellationToken);
        var hall = await GetByIdAsync<HallDto>("halls", TestData.CrossFitHallId, cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.Conflict, cancellationToken);
        Assert.Equal("Кросс-фитнес студия", hall.Name);
    }
}
