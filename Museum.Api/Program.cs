using Museum.Application.Services;
using Museum.Application.Repositories;
using Museum.Infrastructure.Data;
using Museum.Infrastructure.Repositories;
using Museum.Infrastructure.Services;
using Museum.Api.Services;
using Museum.ServiceDefaults;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi();
builder.AddSqlServerDbContext<MuseumDbContext>("museumdb");
builder.Services.AddScoped<IMuseumAnalyticsService, MuseumAnalyticsService>();
builder.Services.AddScoped<IExhibitionsRepository, ExhibitionsRepository>();
builder.Services.AddScoped<IToursRepository, ToursRepository>();
builder.Services.AddScoped<IVisitorsRepository, VisitorsRepository>();
builder.Services.AddScoped<ITicketsRepository, TicketsRepository>();
builder.Services.AddScoped<ITourExhibitionsRepository, TourExhibitionsRepository>();

builder.Services.AddScoped<GeneratedMuseumDataService>();
builder.Services.AddHostedService<GeneratedMuseumDataConsumer>();

var app = builder.Build();

// Apply the InitialCreate migration, including its seed data.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MuseumDbContext>();
    await context.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapDefaultEndpoints();

app.MapControllers();

app.MapGet("/", () => "Museum API is running");

app.Run();
