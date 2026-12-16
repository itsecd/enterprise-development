using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FitnessClub.Integration.Tests.Infrastructure;
using Xunit;

namespace FitnessClub.Integration.Tests.Entities;

/// <summary>
/// Проверяет общие операции чтения всех CRUD-контроллеров через HTTP и MySQL
/// </summary>
public class CrudReadEndpointsTests(ApiFixture fixture)
{
    /// <summary>
    /// Получение списка каждой сущности возвращает 200 и непустой JSON-массив начальных данных
    /// </summary>
    [Theory]
    [InlineData("bookings")]
    [InlineData("clients")]
    [InlineData("halls")]
    [InlineData("specializations")]
    [InlineData("trainers")]
    public async Task GetAll_ShouldReturnSeededEntities(string route)
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        // Act
        using var response = await fixture.Client.GetAsync($"/api/{route}", cancellationToken);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>(
            TestJson.Options,
            cancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(JsonValueKind.Array, result.ValueKind);
        Assert.True(result.GetArrayLength() > 0);
    }

    /// <summary>
    /// Получение каждой сущности по существующему идентификатору возвращает именно её
    /// </summary>
    [Theory]
    [InlineData("bookings")]
    [InlineData("clients")]
    [InlineData("halls")]
    [InlineData("specializations")]
    [InlineData("trainers")]
    public async Task GetById_WhenEntityExists_ShouldReturnRequestedEntity(string route)
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        using var allResponse = await fixture.Client.GetAsync($"/api/{route}", cancellationToken);
        Assert.Equal(HttpStatusCode.OK, allResponse.StatusCode);
        var resources = await allResponse.Content.ReadFromJsonAsync<List<JsonElement>>(
            TestJson.Options,
            cancellationToken);
        Assert.NotNull(resources);
        Assert.NotEmpty(resources);
        var id = resources[0].GetProperty("id").GetInt32();
        // Act
        using var response = await fixture.Client.GetAsync($"/api/{route}/{id}", cancellationToken);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>(
            TestJson.Options,
            cancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(id, result.GetProperty("id").GetInt32());
    }

    /// <summary>
    /// Получение несуществующей сущности каждого типа возвращает Problem Details со статусом 404
    /// </summary>
    [Theory]
    [InlineData("bookings")]
    [InlineData("clients")]
    [InlineData("halls")]
    [InlineData("specializations")]
    [InlineData("trainers")]
    public async Task GetById_WhenEntityDoesNotExist_ShouldReturnNotFound(string route)
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        // Act
        using var response = await fixture.Client.GetAsync($"/api/{route}/{int.MaxValue}", cancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options, cancellationToken);
        Assert.Equal((int)HttpStatusCode.NotFound, problem.GetProperty("status").GetInt32());
    }
}
