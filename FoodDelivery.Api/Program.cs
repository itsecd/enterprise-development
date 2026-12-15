using FoodDelivery.Api.Extensions;
using FoodDelivery.Infrastructure.EfCore;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddSqlServerDbContext<FoodDeliveryDbContext>(
    "Database",
    configureDbContextOptions: options => options.UseLazyLoadingProxies());

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddFoodDeliveryServices();
builder.Services.AddGrpcReceiver(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();
app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<FoodDeliveryDbContext>();
        db.Database.Migrate();
    }

    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
