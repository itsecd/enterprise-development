using DryCleaning.Api.Services;
using DryCleaning.Infrastructure.Data;
using DryCleaning.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddScoped<ICategoryRepository, EfCoreCategoryRepository>();
builder.Services.AddScoped<IClientRepository, EfCoreClientRepository>();
builder.Services.AddScoped<IItemRepository, EfCoreItemRepository>();
builder.Services.AddScoped<IOrderRepository, EfCoreOrderRepository>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<DryCleaningDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("cleaningdb"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("cleaningdb")),
        mysqlOptions => mysqlOptions.MigrationsAssembly("DryCleaning.Infrastructure")
    ).UseSnakeCaseNamingConvention());


builder.AddRabbitMQClient("messaging");
builder.Services.AddScoped<IOrderMessageHandler, OrderMessageHandler>();
builder.Services.AddHostedService<OrderConsumerService>();

var app = builder.Build();

app.MapDefaultEndpoints();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DryCleaningDbContext>();
    dbContext.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseCors("AllowBlazorClient");

app.UseAuthorization();

app.MapControllers();

app.Run();
