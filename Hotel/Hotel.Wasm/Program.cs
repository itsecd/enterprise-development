using Hotel.Wasm;
using Hotel.Wasm.Api;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddHttpClient("HotelApi")
    .AddTypedClient<HotelApiClient>(httpClient =>
    {
        var serverUrl = builder.Configuration["services:hotel-api:https:0"]
            ?? builder.Configuration["services:hotel-api:http:0"]
            ?? builder.Configuration["OpenApi:ServerUrl"]
            ?? throw new InvalidOperationException("Не задан адрес API");

        return new HotelApiClient(httpClient)
        {
            BaseUrl = serverUrl,
            ReadResponseAsString = true
        };
    });

builder.Services.AddTransient<HotelApiWrapper>();
builder.Services.AddMudServices();

await builder.Build().RunAsync();
