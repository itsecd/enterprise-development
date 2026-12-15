using BeautySalon.Domain.Repositories;
using BeautySalon.Infrastructure.EfCore.Repositories;
using System.Text.Json.Serialization;
using BeautySalon.Infrastructure.EfCore.Data;
using Microsoft.EntityFrameworkCore;
using BeautySalon.Server.Grpc;
using BeautySalon.Server.RabbitMq;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Добавляем поддержку контроллеров
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Игнорируем циклические ссылки при сериализации
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddGrpc();

// Регистрация DbContext через Aspire
builder.AddSqlServerDbContext<BeautySalonDbContext>("beautysalondb");

// Регистрация EF Core репозиториев
builder.Services.AddScoped<IClientRepository, EfClientRepository>();
builder.Services.AddScoped<IMasterRepository, EfMasterRepository>();
builder.Services.AddScoped<IServiceRepository, EfServiceRepository>();
builder.Services.AddScoped<IAppointmentRepository, EfAppointmentRepository>();

// Добавляем Swagger для документации API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// Публикатор и фоновый consumer RabbitMQ
builder.Services.AddSingleton<IRabbitMqPublisher, RabbitMqPublisher>();
builder.Services.AddHostedService<RabbitMqConsumer>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<BeautySalonDbContext>();
    await dbContext.Database.MigrateAsync(); 
}

// Настраиваем Swagger UI
app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "v1");
});;

app.MapControllers();
app.MapGrpcService<AppointmentGrpcService>();
app.MapDefaultEndpoints();

app.Run();