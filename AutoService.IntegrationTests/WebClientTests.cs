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
        await using var context = await browser.NewContextAsync(new()
        {
            BaseURL = web.BaseAddress!.AbsoluteUri,
            Locale = "ru-RU",
            TimezoneId = "UTC",
            ViewportSize = new() { Width = 1440, Height = 1000 }
        });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(30_000);
        SetDefaultExpectTimeout(30_000);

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
