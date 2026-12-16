using FoodDelivery.Client;
using FoodDelivery.Client.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["services:fooddelivery-api:http:0"]
    ?? builder.Configuration["services:fooddelivery-api:https:0"]
    ?? builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("Адрес API 'ApiBaseUrl' не настроен");

builder.Services.AddScoped(_ => new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl)
});
builder.Services.AddScoped<FoodDeliveryApiClient>();

await builder.Build().RunAsync();
