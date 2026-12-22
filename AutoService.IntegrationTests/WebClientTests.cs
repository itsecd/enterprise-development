using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using AutoService.Contracts;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace AutoService.IntegrationTests;

/// <summary>Проверяет веб-клиент, запущенный через Aspire, в Chromium.</summary>
[Collection(nameof(SqlServerApiCollection))]
public sealed class WebClientTests(SqlServerApiFixture fixture)
{
    [Fact]
    public async Task WebClientStartsOnAspirePortAndSupportsTheMainScenarios()
    {
        var ct = TestContext.Current.CancellationToken;
        using var web = await fixture.CreateWebClientAsync(ct);
        using var health = await web.GetAsync("/health", ct);
        health.EnsureSuccessStatusCode();
        var orders = await web.GetFromJsonAsync<OrderResponse[]>("/api/orders", ct);
        Assert.NotNull(orders);
        Assert.Equal(17, orders.Length);

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        await using var context = await CreateContextAsync(browser, web);
        var page = await context.NewPageAsync();

        await page.GotoAsync("/");
        await Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Заказы", Exact = true })).ToBeVisibleAsync();
        await Expect(page.GetByRole(AriaRole.Link, new() { NameRegex = new Regex(@"^№ \d+$") })).ToHaveCountAsync(17);
        await SaveScreenshotAsync(page, "lab5-orders.png");

        await page.GetByRole(AriaRole.Link, new() { Name = "Автомобили", Exact = true }).ClickAsync();
        await Expect(page.Locator("tbody tr")).ToHaveCountAsync(11);
        await SaveScreenshotAsync(page, "lab5-cars.png");
        await page.GetByRole(AriaRole.Searchbox).FillAsync("А101АА163");
        await Expect(page.GetByRole(AriaRole.Cell, new() { Name = "А101АА163" })).ToBeVisibleAsync();
        await Expect(page.Locator("tbody tr")).ToHaveCountAsync(1);

        await page.GetByRole(AriaRole.Link, new() { Name = "Заказы", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Link, new() { Name = "№ 4", Exact = true }).ClickAsync();
        await Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Заказ № 4", Exact = true })).ToBeVisibleAsync();
        var receipt = page.Locator("#receipt-date");
        var issue = page.Locator("#issue-date");
        await Expect(receipt).ToBeVisibleAsync();
        await SaveScreenshotAsync(page, "lab5-order.png");

        await page.GetByRole(AriaRole.Link, new() { Name = "Изменить заказ", Exact = true }).ClickAsync();
        await Expect(page.GetByLabel("Автомобиль и владелец")).ToBeVisibleAsync();
        await SaveScreenshotAsync(page, "lab5-order-edit.png");
        await page.GotoAsync("/orders/4");

        const string orderPath = "/api/orders/4";
        var original = Assert.Single(orders, order => order.Id == 4);
        var save = page.GetByRole(AriaRole.Button, new() { Name = "Сохранить даты" });
        await receipt.FillAsync("2026-10-15T10:00");
        await issue.FillAsync("2026-10-15T09:00");
        await save.ClickAsync();
        await Expect(page.GetByRole(AriaRole.Alert)).ToContainTextAsync("Дата выдачи должна быть не раньше даты приёма");

        await issue.FillAsync("2026-10-15T12:30");
        try
        {
            await save.ClickAsync();
            await Expect(page.GetByText("Изменения сохранены.")).ToBeVisibleAsync();

            var saved = await fixture.Client.GetFromJsonAsync<OrderResponse>(orderPath, ct);
            Assert.NotNull(saved);
            Assert.Equal(new DateTimeOffset(2026, 10, 15, 10, 0, 0, TimeSpan.Zero), saved.ReceiptDate);
            Assert.Equal(new DateTimeOffset(2026, 10, 15, 12, 30, 0, TimeSpan.Zero), saved.IssueDate);
            Assert.Equal(original.CarId, saved.CarId);
            Assert.Equal(original.ClientId, saved.ClientId);
            Assert.Equal(original.MechanicId, saved.MechanicId);
            Assert.Equal(original.WorkTypeIds, saved.WorkTypeIds);
        }
        finally
        {
            using var restore = await fixture.Client.PatchAsJsonAsync($"{orderPath}/dates", new OrderDatesInput
            {
                ReceiptDate = original.ReceiptDate,
                IssueDate = original.IssueDate
            }, ct);
            restore.EnsureSuccessStatusCode();
        }

        await page.GetByRole(AriaRole.Link, new() { Name = "Аналитика", Exact = true }).ClickAsync();
        await Expect(page.GetByRole(AriaRole.Columnheader, new() { Name = "Заказов", Exact = true })).ToBeVisibleAsync();
        await Expect(page.Locator("tbody tr")).ToHaveCountAsync(5);
        await SaveScreenshotAsync(page, "lab5-analytics.png");

        var show = page.GetByRole(AriaRole.Button, new() { Name = "Показать отчёт" });
        await page.GetByRole(AriaRole.Button, new() { Name = "Механики по виду работ" }).ClickAsync();
        await page.Locator("#report-work-type").SelectOptionAsync("5");
        await show.ClickAsync();
        await Expect(page.Locator("tbody tr")).ToHaveCountAsync(2);

        await page.GetByRole(AriaRole.Button, new() { Name = "Клиенты механика" }).ClickAsync();
        await page.Locator("#report-mechanic").SelectOptionAsync("1");
        await show.ClickAsync();
        await Expect(page.Locator("tbody tr")).ToHaveCountAsync(3);

        await page.GetByRole(AriaRole.Button, new() { Name = "Повторные обращения" }).ClickAsync();
        await page.Locator("#report-date").FillAsync("2026-09-30T00:00");
        await show.ClickAsync();
        await Expect(page.Locator("tbody tr")).ToHaveCountAsync(4);

        await page.GetByRole(AriaRole.Button, new() { Name = "Стоимость заказа" }).ClickAsync();
        await page.Locator("#report-order").SelectOptionAsync("4");
        await show.ClickAsync();
        await Expect(page.GetByRole(AriaRole.Cell, new() { NameRegex = new Regex(@"8\s500,00\s₽") })).ToBeVisibleAsync();
    }

    [Fact]
    public async Task WebClientEditsAllEntitiesAndDisplaysServerValidation()
    {
        var ct = TestContext.Current.CancellationToken;
        using var web = await fixture.CreateWebClientAsync(ct);
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        await using var context = await CreateContextAsync(browser, web);
        var page = await context.NewPageAsync();
        var created = new Stack<string>();

        try
        {
            await page.GotoAsync("/");
            await page.GetByRole(AriaRole.Link, new() { Name = "Справочники", Exact = true }).ClickAsync();
            await Expect(page.GetByRole(AriaRole.Link, new() { Name = "Иванов Алексей Сергеевич" })).ToBeVisibleAsync();
            await SaveScreenshotAsync(page, "lab5-catalogues.png");

            await page.GetByRole(AriaRole.Link, new() { Name = "Добавить клиента" }).ClickAsync();
            await page.GetByLabel("ФИО").FillAsync("Клиент проверки");
            await page.GetByLabel("Телефон").FillAsync("+7 000 000-00-81");
            var clientId = await CreateRecordAsync(page, "/api/clients", created);

            await page.GetByRole(AriaRole.Link, new() { Name = "Клиент проверки", Exact = true }).ClickAsync();
            await page.GetByLabel("ФИО").FillAsync("Клиент проверки обновлён");
            await UpdateRecordAsync(page, $"/api/clients/{clientId}");
            await Expect(page.GetByRole(AriaRole.Link, new() { Name = "Клиент проверки обновлён" })).ToBeVisibleAsync();

            await page.GetByRole(AriaRole.Link, new() { Name = "Механики", Exact = true }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Добавить механика" }).ClickAsync();
            await page.GetByLabel("ФИО").FillAsync("Механик проверки");
            await page.GetByLabel("Серия и номер паспорта").FillAsync("0000 001391");
            await page.GetByLabel("Специализация").SelectOptionAsync("Electrical");
            await page.GetByLabel("Стаж, лет").FillAsync("8");
            var mechanicId = await CreateRecordAsync(page, "/api/mechanics", created);

            await page.GetByRole(AriaRole.Link, new() { Name = "Механик проверки", Exact = true }).ClickAsync();
            await page.GetByLabel("Стаж, лет").FillAsync("9");
            await UpdateRecordAsync(page, $"/api/mechanics/{mechanicId}");
            var mechanic = await fixture.Client.GetFromJsonAsync<MechanicResponse>($"/api/mechanics/{mechanicId}", ct);
            Assert.NotNull(mechanic);
            Assert.Equal(9, mechanic.Experience);

            await page.GetByRole(AriaRole.Link, new() { Name = "Виды работ", Exact = true }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Добавить вид работ" }).ClickAsync();
            const string workName = "Проверка проводки для теста";
            await page.GetByLabel("Название").FillAsync(workName);
            await page.GetByLabel("Категория").SelectOptionAsync("Electrical");
            await page.GetByLabel("Стоимость, ₽").FillAsync("1300.50");
            var workId = await CreateRecordAsync(page, "/api/work-types", created);

            await page.GetByRole(AriaRole.Link, new() { Name = workName, Exact = true }).ClickAsync();
            await page.GetByLabel("Стоимость, ₽").FillAsync("1400.75");
            await UpdateRecordAsync(page, $"/api/work-types/{workId}");
            var work = await fixture.Client.GetFromJsonAsync<WorkTypeResponse>($"/api/work-types/{workId}", ct);
            Assert.NotNull(work);
            Assert.Equal(1400.75m, work.Cost);

            await page.GetByRole(AriaRole.Link, new() { Name = "Автомобили", Exact = true }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Добавить автомобиль" }).ClickAsync();
            await page.GetByLabel("Владелец").SelectOptionAsync(clientId.ToString());
            await page.GetByLabel("Госномер").FillAsync("Р831ТЕ163");
            await page.GetByLabel("Марка").FillAsync("Lada");
            await page.GetByLabel("Модель").FillAsync("Vesta");
            await page.GetByLabel("Год выпуска").FillAsync("2022");
            var carId = await CreateRecordAsync(page, "/api/cars", created);

            await page.GetByRole(AriaRole.Link, new() { Name = "Р831ТЕ163", Exact = true }).ClickAsync();
            await Expect(page.GetByLabel("Владелец")).ToHaveValueAsync("Клиент проверки обновлён");
            await page.GetByLabel("Модель").FillAsync("Vesta SW");
            await UpdateRecordAsync(page, $"/api/cars/{carId}");
            await Expect(page.GetByRole(AriaRole.Cell, new() { Name = "Lada Vesta SW", Exact = true })).ToBeVisibleAsync();

            await page.GetByRole(AriaRole.Link, new() { Name = "Заказы", Exact = true }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Новый заказ" }).ClickAsync();
            await page.GetByLabel("Автомобиль и владелец").SelectOptionAsync(carId.ToString());
            await page.GetByLabel("Механик", new() { Exact = true }).SelectOptionAsync(mechanicId.ToString());
            await page.GetByLabel("Дата приёма").FillAsync("2026-10-15T10:00");

            var invalid = await SubmitAsync(page, "POST", "/api/orders");
            Assert.Equal(400, invalid.Status);
            var problem = await invalid.JsonAsync();
            Assert.NotNull(problem);
            var validation = problem.Value.GetProperty("errors").GetProperty("WorkTypeIds")[0].GetString();
            Assert.False(string.IsNullOrWhiteSpace(validation));
            await Expect(page.GetByRole(AriaRole.Alert)).ToContainTextAsync(validation);

            await page.GetByRole(AriaRole.Checkbox, new() { NameRegex = new Regex(workName) }).CheckAsync();
            var orderId = await CreateRecordAsync(page, "/api/orders", created);
            await page.GetByRole(AriaRole.Link, new() { Name = "Изменить заказ", Exact = true }).ClickAsync();
            await page.GetByLabel("Дата выдачи").FillAsync("2026-10-15T12:00");
            await UpdateRecordAsync(page, $"/api/orders/{orderId}");

            var order = await fixture.Client.GetFromJsonAsync<OrderResponse>($"/api/orders/{orderId}", ct);
            Assert.NotNull(order);
            Assert.Equal(carId, order.CarId);
            Assert.Equal(clientId, order.ClientId);
            Assert.Equal(mechanicId, order.MechanicId);
            Assert.Equal([workId], order.WorkTypeIds);
            Assert.Equal(new DateTimeOffset(2026, 10, 15, 12, 0, 0, TimeSpan.Zero), order.IssueDate);

            await page.GetByRole(AriaRole.Link, new() { Name = "Изменить заказ", Exact = true }).ClickAsync();
            await DeleteRecordAsync(page, $"/api/orders/{orderId}");
            await page.GetByRole(AriaRole.Link, new() { Name = "Автомобили", Exact = true }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Р831ТЕ163", Exact = true }).ClickAsync();
            await DeleteRecordAsync(page, $"/api/cars/{carId}");

            await page.GetByRole(AriaRole.Link, new() { Name = "Справочники", Exact = true }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Клиент проверки обновлён", Exact = true }).ClickAsync();
            await DeleteRecordAsync(page, $"/api/clients/{clientId}");
            await page.GetByRole(AriaRole.Link, new() { Name = "Механики", Exact = true }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Механик проверки", Exact = true }).ClickAsync();
            await DeleteRecordAsync(page, $"/api/mechanics/{mechanicId}");
            await page.GetByRole(AriaRole.Link, new() { Name = "Виды работ", Exact = true }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = workName, Exact = true }).ClickAsync();
            await DeleteRecordAsync(page, $"/api/work-types/{workId}");
        }
        finally
        {
            foreach (var path in created)
            {
                using var cleanup = await fixture.Client.DeleteAsync(path, ct);
                if (cleanup.StatusCode != HttpStatusCode.NotFound)
                {
                    cleanup.EnsureSuccessStatusCode();
                }
            }
        }
    }

    private static Task<IBrowserContext> CreateContextAsync(IBrowser browser, HttpClient web)
    {
        SetDefaultExpectTimeout(30_000);
        return browser.NewContextAsync(new()
        {
            BaseURL = web.BaseAddress!.AbsoluteUri,
            Locale = "ru-RU",
            TimezoneId = "UTC",
            ViewportSize = new() { Width = 1440, Height = 1000 }
        });
    }

    private static async Task<int> CreateRecordAsync(IPage page, string path, Stack<string> created)
    {
        var response = await SubmitAsync(page, "POST", path);
        Assert.Equal(201, response.Status);
        var json = await response.JsonAsync();
        Assert.NotNull(json);
        var id = json.Value.GetProperty("id").GetInt32();
        created.Push($"{path}/{id}");

        return id;
    }

    private static async Task UpdateRecordAsync(IPage page, string path)
    {
        var response = await SubmitAsync(page, "PUT", path);
        Assert.Equal(204, response.Status);
    }

    private static Task<IResponse> SubmitAsync(IPage page, string method, string path)
    {
        return page.RunAndWaitForResponseAsync(
            () => page.GetByRole(AriaRole.Button, new() { Name = "Сохранить", Exact = true }).ClickAsync(),
            response => response.Request.Method == method && new Uri(response.Url).AbsolutePath == path);
    }

    private static async Task DeleteRecordAsync(IPage page, string path)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Удалить", Exact = true }).ClickAsync();
        var response = await page.RunAndWaitForResponseAsync(
            () => page.GetByRole(AriaRole.Button, new() { Name = "Подтвердить удаление", Exact = true }).ClickAsync(),
            response => response.Request.Method == "DELETE" && new Uri(response.Url).AbsolutePath == path);
        Assert.Equal(204, response.Status);
    }

    private static async Task SaveScreenshotAsync(IPage page, string fileName)
    {
        var directory = Environment.GetEnvironmentVariable("AUTOSERVICE_SCREENSHOT_DIRECTORY");
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
            await page.ScreenshotAsync(new() { Path = Path.Combine(directory, fileName), FullPage = true });
        }
    }
}
