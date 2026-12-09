using AutoService.Api;
using AutoService.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.AddSqlServerDbContext<AutoServiceDbContext>("autoservice");

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var database = scope.ServiceProvider.GetRequiredService<AutoServiceDbContext>();
    await database.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health");

var api = app.MapGroup("/api");
CatalogEndpoints.Map(api);
CarEndpoints.Map(api);
OrderEndpoints.Map(api);
ReportEndpoints.Map(api);

await app.RunAsync();
