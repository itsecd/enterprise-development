using FitnessGym.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddHttpForwarder();
var apiEndpoint = builder.Configuration["ApiEndpoint"]
    ?? throw new InvalidOperationException("Set ApiEndpoint or launch the client through the Aspire AppHost.");

var app = builder.Build();
app.MapStaticAssets();
app.MapForwarder("/api/{**path}", apiEndpoint);
app.MapDefaultEndpoints();
app.MapFallbackToFile("index.html");
app.Run();
