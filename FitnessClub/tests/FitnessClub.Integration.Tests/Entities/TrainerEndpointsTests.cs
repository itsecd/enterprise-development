using System.Net;
using System.Net.Http.Json;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Integration.Tests.Infrastructure;
using Xunit;

namespace FitnessClub.Integration.Tests.Entities;

/// <summary>
/// Проверяет CRUD-операции тренеров и их связи со специализациями через API
/// </summary>
public class TrainerEndpointsTests(ApiFixture fixture) : ApiTestBase(fixture)
{
    /// <summary>
    /// Созданный тренер сохраняется вместе с названием связанной специализации
    /// </summary>
    [Fact]
    public async Task Create_WithValidData_ShouldPersistTrainerAndSpecialization()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var specializations = await GetAllAsync<SpecializationDto>("specializations", cancellationToken);
        var yoga = specializations.Single(specialization => specialization.Name == "Йога");
        var payload = TestData.CreateTrainer(yoga.Id);
        // Act
        var created = await CreateAsync<TrainerDto>("trainers", payload, cancellationToken);
        var persisted = await GetByIdAsync<TrainerDto>("trainers", created.Id, cancellationToken);
        // Assert
        Assert.Equal(payload.FullName, persisted.FullName);
        Assert.Equal(payload.PassportNumber, persisted.PassportNumber);
        Assert.Equal(yoga.Id, persisted.SpecializationId);
        Assert.Equal(yoga.Name, persisted.SpecializationName);
    }

    /// <summary>
    /// Создание тренера с паспортом существующего человека возвращает 409
    /// </summary>
    [Fact]
    public async Task Create_WithExistingPassport_ShouldReturnConflict()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var trainers = await GetAllAsync<TrainerDto>("trainers", cancellationToken);
        var specializations = await GetAllAsync<SpecializationDto>("specializations", cancellationToken);
        var payload = TestData.CreateTrainer(specializations[0].Id) with
        {
            PassportNumber = trainers[0].PassportNumber
        };
        // Act
        using var response = await PostAsync("trainers", payload, cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.Conflict, cancellationToken);
    }

    /// <summary>
    /// Создание тренера с несуществующей специализацией возвращает 404 и не создаёт запись
    /// </summary>
    [Fact]
    public async Task Create_WithMissingSpecialization_ShouldReturnNotFound()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var payload = TestData.CreateTrainer(int.MaxValue);
        // Act
        using var response = await PostAsync("trainers", payload, cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.NotFound, cancellationToken);
    }
    /// <summary>
    /// Обновление тренера с его собственным паспортом сохраняет стаж и новую специализацию
    /// </summary>
    [Fact]
    public async Task Update_WithItsOwnPassport_ShouldPersistChanges()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var specializations = await GetAllAsync<SpecializationDto>("specializations", cancellationToken);
        var original = TestData.CreateTrainer(specializations[0].Id);
        var created = await CreateAsync<TrainerDto>("trainers", original, cancellationToken);
        var updated = original with
        {
            Experience = original.Experience + 1,
            SpecializationId = specializations[1].Id
        };
        // Act
        using var response = await PutAsync("trainers", created.Id, updated, cancellationToken);
        var result = await response.Content.ReadFromJsonAsync<TrainerDto>(TestJson.Options, cancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(updated.Experience, result.Experience);
        Assert.Equal(updated.SpecializationId, result.SpecializationId);
        Assert.Equal(original.PassportNumber, result.PassportNumber);
        var persisted = await GetByIdAsync<TrainerDto>("trainers", created.Id, cancellationToken);
        Assert.Equal(updated.Experience, persisted.Experience);
        Assert.Equal(updated.SpecializationId, persisted.SpecializationId);
    }

    /// <summary>
    /// Тренер с бронированиями не удаляется, а API возвращает 409
    /// </summary>
    [Fact]
    public async Task Delete_WithBookings_ShouldReturnConflictAndKeepTrainer()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var bookings = await GetAllAsync<BookingDto>("bookings", cancellationToken);
        var trainerId = bookings[0].TrainerId;
        // Act
        using var response = await DeleteAsync("trainers", trainerId, cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.Conflict, cancellationToken);
        var persisted = await GetByIdAsync<TrainerDto>("trainers", trainerId, cancellationToken);
        Assert.Equal(trainerId, persisted.Id);
    }
}
