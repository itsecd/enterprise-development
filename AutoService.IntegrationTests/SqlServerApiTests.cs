using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace AutoService.IntegrationTests;

/// <summary>Проверяет миграции, CRUD, связи и аналитические запросы через API.</summary>
/// <param name="fixture">Оркестрируемый экземпляр API и базы.</param>
[Collection(nameof(SqlServerApiCollection))]
public sealed class SqlServerApiTests(SqlServerApiFixture fixture)
{
    private HttpClient Client => fixture.Client;

    [Fact]
    public async Task SeedMigrationsPopulateAllEntitiesAndReportsReturnExactResults()
    {
        var ct = TestContext.Current.CancellationToken;

        var openApi = await Client.GetFromJsonAsync<JsonElement>("/openapi/v1.json", ct);
        var paths = openApi.GetProperty("paths");
        var createOrder = paths.GetProperty("/api/orders").GetProperty("post");
        Assert.StartsWith("Оформляет заказ", createOrder.GetProperty("summary").GetString());
        Assert.True(paths.GetProperty("/api/reports/repeat-clients").TryGetProperty("get", out _));
        using var scalar = await Client.GetAsync("/scalar/v1", ct);
        Assert.Equal(HttpStatusCode.OK, scalar.StatusCode);
        Assert.Equal("text/html", scalar.Content.Headers.ContentType?.MediaType);

        Assert.Equal(11, (await ReadItemsAsync("/api/cars", ct)).Length);
        Assert.Equal(10, (await ReadItemsAsync("/api/clients", ct)).Length);
        Assert.Equal(10, (await ReadItemsAsync("/api/mechanics", ct)).Length);
        Assert.Equal(10, (await ReadItemsAsync("/api/work-types", ct)).Length);
        Assert.Equal(17, (await ReadItemsAsync("/api/orders", ct)).Length);

        Assert.Equal([2, 7], Ids(await ReadItemsAsync("/api/reports/work-types/5/mechanics", ct)));
        Assert.Equal([2, 1, 3], Ids(await ReadItemsAsync("/api/reports/mechanics/1/clients", ct)));

        var repeats = await ReadItemsAsync("/api/reports/repeat-clients?referenceDate=2026-09-30T00:00:00Z", ct);
        Assert.Equal([(1, 3), (6, 2), (7, 2), (8, 2)], repeats.Select(item =>
            (item.GetProperty("clientId").GetInt32(), item.GetProperty("orderCount").GetInt32())));

        var orderCost = await Client.GetFromJsonAsync<JsonElement>("/api/reports/orders/4/cost", ct);
        Assert.Equal(8500m, orderCost.GetProperty("totalCost").GetDecimal());

        var topWorkTypes = await ReadItemsAsync("/api/reports/work-types/top", ct);
        Assert.Equal([(1, 6), (2, 5), (3, 4), (5, 4), (4, 2)], topWorkTypes.Select(item =>
            (item.GetProperty("id").GetInt32(), item.GetProperty("orderCount").GetInt32())));

        using var missingOrder = await Client.GetAsync("/api/reports/orders/0/cost", ct);
        Assert.Equal(HttpStatusCode.NotFound, missingOrder.StatusCode);
    }

    [Fact]
    public async Task CrudPersistsAllEntitiesAndEnforcesOrderRelationships()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = await CreateAsync("/api/clients", new { fullName = "Тестовый клиент", phone = "+7 000 000-00-55" }, ct);
        var car = await CreateAsync("/api/cars", new { clientId = client, govNumber = "А001АА001", brand = "Lada", model = "Vesta", year = 2024 }, ct);
        var mechanic = await CreateAsync("/api/mechanics", new
        {
            passportNumber = "0000 000099",
            fullName = "Тестовый механик",
            specialization = 4,
            experience = 2
        }, ct);
        var work = await CreateAsync("/api/work-types", new { name = "Тестовая работа", category = 4, cost = 123.45m, durationMinutes = 45 }, ct);
        var orderInput = new
        {
            carId = car,
            clientId = client,
            mechanicId = mechanic,
            workTypeIds = new[] { work },
            receiptDate = new DateTimeOffset(2026, 11, 1, 12, 0, 0, TimeSpan.FromHours(3)),
            issueDate = (DateTimeOffset?)null
        };
        var order = await CreateAsync("/api/orders", orderInput, ct);

        using var invalidOwner = await Client.PostAsJsonAsync("/api/orders", orderInput with { clientId = 1 }, ct);
        Assert.Equal(HttpStatusCode.BadRequest, invalidOwner.StatusCode);
        var validation = await invalidOwner.Content.ReadFromJsonAsync<JsonElement>(ct);
        Assert.True(validation.GetProperty("errors").TryGetProperty("CarId", out _));
        using var duplicateWork = await Client.PostAsJsonAsync("/api/orders", orderInput with { workTypeIds = new[] { work, work } }, ct);
        Assert.Equal(HttpStatusCode.BadRequest, duplicateWork.StatusCode);
        using var invalidClient = await Client.PostAsJsonAsync("/api/clients", new { fullName = "" }, ct);
        Assert.Equal(HttpStatusCode.BadRequest, invalidClient.StatusCode);

        using var carInUse = await Client.DeleteAsync($"/api/cars/{car}", ct);
        Assert.Equal(HttpStatusCode.Conflict, carInUse.StatusCode);
        Assert.Equal("application/problem+json", carInUse.Content.Headers.ContentType?.MediaType);
        using var clientInUse = await Client.DeleteAsync($"/api/clients/{client}", ct);
        Assert.Equal(HttpStatusCode.Conflict, clientInUse.StatusCode);
        using var workTypeInUse = await Client.DeleteAsync($"/api/work-types/{work}", ct);
        Assert.Equal(HttpStatusCode.Conflict, workTypeInUse.StatusCode);

        await UpdateAsync($"/api/clients/{client}", new { fullName = "Обновлённый клиент", phone = (string?)null }, ct);
        await UpdateAsync($"/api/cars/{car}", new { govNumber = "А002АА001", brand = "Lada", model = "Granta", year = 2023 }, ct);
        await UpdateAsync($"/api/mechanics/{mechanic}", new
        {
            passportNumber = "0000 000099",
            fullName = "Обновлённый механик",
            specialization = 4,
            experience = 3
        }, ct);
        await UpdateAsync($"/api/work-types/{work}", new { name = "Обновлённая работа", category = 4, cost = 345.67m, durationMinutes = 60 }, ct);
        await UpdateAsync($"/api/orders/{order}", orderInput with
        {
            carId = 1,
            clientId = 1,
            workTypeIds = new[] { work, 1 },
            issueDate = orderInput.receiptDate.AddHours(2)
        }, ct);

        var savedOrder = await Client.GetFromJsonAsync<JsonElement>($"/api/orders/{order}", ct);
        Assert.Equal(1, savedOrder.GetProperty("carId").GetInt32());
        Assert.Equal(1, savedOrder.GetProperty("clientId").GetInt32());
        Assert.Equal(mechanic, savedOrder.GetProperty("mechanicId").GetInt32());
        Assert.Equal([1, work], savedOrder.GetProperty("workTypeIds").EnumerateArray().Select(item => item.GetInt32()));
        Assert.Equal(orderInput.receiptDate.ToUniversalTime(), savedOrder.GetProperty("receiptDate").GetDateTimeOffset());
        Assert.Equal(orderInput.receiptDate.ToUniversalTime().AddHours(2), savedOrder.GetProperty("issueDate").GetDateTimeOffset());

        var orderCost = await Client.GetFromJsonAsync<JsonElement>($"/api/reports/orders/{order}/cost", ct);
        Assert.Equal(2745.67m, orderCost.GetProperty("totalCost").GetDecimal());

        await DeleteAsync($"/api/orders/{order}", ct);
        await DeleteAsync($"/api/cars/{car}", ct);
        await DeleteAsync($"/api/clients/{client}", ct);
        await DeleteAsync($"/api/mechanics/{mechanic}", ct);
        await DeleteAsync($"/api/work-types/{work}", ct);
    }

    [Fact]
    public async Task ClientSurvivesMigrationRerunAndApiRestart()
    {
        var ct = TestContext.Current.CancellationToken;
        const string name = "Клиент после перезапуска";
        var clientId = await CreateAsync("/api/clients", new { fullName = name }, ct);

        await using (var db = await fixture.CreateDbContextAsync(ct))
        {
            var migrations = (await db.Database.GetAppliedMigrationsAsync(ct)).ToArray();
            Assert.Equal(3, migrations.Length);
            Assert.EndsWith("_RecordOrderImports", migrations[^1]);
            Assert.Equal(db.Database.GetMigrations(), migrations);
            var clientCount = await db.Clients.CountAsync(ct);

            await db.Database.MigrateAsync(ct);

            Assert.Equal(migrations, await db.Database.GetAppliedMigrationsAsync(ct));
            Assert.Equal(clientCount, await db.Clients.CountAsync(ct));
            Assert.Equal(17, await db.Orders.CountAsync(ct));
        }

        await fixture.RestartApiAsync(ct);
        var path = $"/api/clients/{clientId}";
        var saved = await Client.GetFromJsonAsync<JsonElement>(path, ct);

        Assert.Equal(name, saved.GetProperty("fullName").GetString());
        await DeleteAsync(path, ct);
    }

    private async Task<int> CreateAsync(string path, object input, CancellationToken ct)
    {
        using var response = await Client.PostAsJsonAsync(path, input, ct);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var location = Assert.IsType<Uri>(response.Headers.Location);
        var saved = await Client.GetFromJsonAsync<JsonElement>(location, ct);

        return saved.GetProperty("id").GetInt32();
    }

    private async Task UpdateAsync(string path, object input, CancellationToken ct)
    {
        using var response = await Client.PutAsJsonAsync(path, input, ct);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    private async Task DeleteAsync(string path, CancellationToken ct)
    {
        using var response = await Client.DeleteAsync(path, ct);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var missing = await Client.GetAsync(path, ct);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    private async Task<JsonElement[]> ReadItemsAsync(string path, CancellationToken ct)
    {
        return await Client.GetFromJsonAsync<JsonElement[]>(path, ct) ?? [];
    }

    private static IEnumerable<int> Ids(IEnumerable<JsonElement> items)
    {
        return items.Select(item => item.GetProperty("id").GetInt32());
    }
}
