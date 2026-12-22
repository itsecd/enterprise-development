using FoodDelivery.Wasm;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiUrl = builder.Configuration["services:food-delivery-api:http:0"]
    ?? builder.Configuration["OpenApi:ServerUrl"]
    ?? throw new InvalidOperationException("Не задан адрес API службы доставки.");

builder.Services.AddScoped(_ => new FoodDeliveryClient(new HttpClient())
{
    BaseUrl = apiUrl.TrimEnd('/')
});
builder.Services.AddMudServices();

await builder.Build().RunAsync();
