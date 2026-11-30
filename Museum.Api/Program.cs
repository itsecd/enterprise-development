using Museum.Application.Services;
using Museum.Application.Repositories;
using Museum.Application.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Museum.Shared.Enums;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    options.AddSchemaTransformer((schema, context, cancellationToken) =>
    {
        if (context.JsonTypeInfo.Type == typeof(TicketType))
        {
            schema.Description = "Тип билета: 0 — Adult (полный), 1 — Concessionary (льготный).";
        }

        return Task.CompletedTask;
    });
});

builder.Services.AddDbContext<MuseumDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("museumdb")));
builder.Services.AddScoped<IMuseumAnalyticsService, MuseumAnalyticsService>();
builder.Services.AddScoped<IExhibitionsRepository, ExhibitionsRepository>();
builder.Services.AddScoped<IToursRepository, ToursRepository>();
builder.Services.AddScoped<IVisitorsRepository, VisitorsRepository>();
builder.Services.AddScoped<ITicketsRepository, TicketsRepository>();
builder.Services.AddScoped<ITourExhibitionsRepository, TourExhibitionsRepository>();

var app = builder.Build();

// Apply the InitialCreate migration, including its seed data.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MuseumDbContext>();
    context.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/", () => "Museum API is running");

app.Run();
