using FitnessClub.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddHttpForwarder();
var apiEndpoint = builder.Configuration["ApiEndpoint"]
    ?? throw new InvalidOperationException(
        "Не задан ApiEndpoint. Запускайте клиент через Aspire AppHost " +
        "или укажите адрес API в переменной ApiEndpoint.");

var app = builder.Build();
app.MapStaticAssets();
app.MapForwarder("/api/{**path}", apiEndpoint);
app.MapDefaultEndpoints();
app.MapFallbackToFile("index.html");
app.Run();
