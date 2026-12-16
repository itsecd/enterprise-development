using System.Net;
using System.Net.Http.Json;
using FitnessClub.Contracts.Dtos.Edit;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Integration.Tests.Infrastructure;
using Xunit;

namespace FitnessClub.Integration.Tests.Entities;

/// <summary>
/// Проверяет CRUD-операции и ограничения целостности специализаций через HTTP
/// </summary>
public class SpecializationEndpointsTests(ApiFixture fixture) : ApiTestBase(fixture)
{
    /// <summary>
    /// Специализация создаётся, изменяется, читается из базы и удаляется
    /// </summary>
    [Fact]
    public async Task Specialization_ShouldSupportCreateUpdateAndDelete()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var original = TestData.CreateSpecialization();
        // Act
        var created = await CreateAsync<SpecializationDto>(
            "specializations",
            original,
            cancellationToken);
        var updated = original with { Name = $"Изменённая специализация {Guid.NewGuid():N}" };
        using var updateResponse = await PutAsync(
            "specializations",
            created.Id,
            updated,
            cancellationToken);
        var result = await updateResponse.Content.ReadFromJsonAsync<SpecializationDto>(
            TestJson.Options,
            cancellationToken);
        var persisted = await GetByIdAsync<SpecializationDto>(
            "specializations",
            created.Id,
            cancellationToken);
        using var deleteResponse = await DeleteAsync("specializations", created.Id, cancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(updated.Name, result.Name);
        Assert.Equal(updated.Name, persisted.Name);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    /// <summary>
    /// Создание специализации с уже занятым названием возвращает 409
    /// </summary>
    [Fact]
    public async Task Create_WithExistingName_ShouldReturnConflict()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        // Act
        using var response = await PostAsync(
            "specializations",
            new SpecializationEditDto { Name = "Йога" },
            cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.Conflict, cancellationToken);
    }

    /// <summary>
    /// Конфликт названий при обновлении не изменяет исходную специализацию
    /// </summary>
    [Fact]
    public async Task Update_WithExistingName_ShouldReturnConflictAndPreserveOriginal()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var original = TestData.CreateSpecialization();
        var created = await CreateAsync<SpecializationDto>(
            "specializations",
            original,
            cancellationToken);
        // Act
        using var response = await PutAsync(
            "specializations",
            created.Id,
            new SpecializationEditDto { Name = "Йога" },
            cancellationToken);
        var persisted = await GetByIdAsync<SpecializationDto>(
            "specializations",
            created.Id,
            cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.Conflict, cancellationToken);
        Assert.Equal(original.Name, persisted.Name);
    }

    /// <summary>
    /// Специализация, назначенная тренерам, не удаляется и возвращает 409
    /// </summary>
    [Fact]
    public async Task Delete_WithAssignedTrainers_ShouldReturnConflict()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var specializations = await GetAllAsync<SpecializationDto>("specializations", cancellationToken);
        var yoga = specializations.Single(specialization => specialization.Name == "Йога");
        // Act
        using var response = await DeleteAsync("specializations", yoga.Id, cancellationToken);
        var persisted = await GetByIdAsync<SpecializationDto>(
            "specializations",
            yoga.Id,
            cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.Conflict, cancellationToken);
        Assert.Equal(yoga.Name, persisted.Name);
    }
}
