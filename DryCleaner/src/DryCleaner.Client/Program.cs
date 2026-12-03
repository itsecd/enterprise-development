using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Authorization;
using DryCleaner.Client;
using DryCleaner.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!)
});

// Настройка авторизации
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

// Регистрация сервиса аутентификации
builder.Services.AddScoped<AuthService>();

builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<AuthService>());

builder.Services.AddScoped<CrudApiService>();

await builder.Build().RunAsync();