using DryCleaning.Api.Middleware;
using DryCleaning.Application.Services;
using DryCleaning.Contracts.Interfaces;
using DryCleaning.Domain.Interfaces;
using DryCleaning.Domain;
using Microsoft.EntityFrameworkCore;
using DryCleaning.Infrastructure.Postgres;
using DryCleaning.Infrastructure.Postgres.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    foreach (var assembly in new[] { typeof(Program).Assembly, typeof(IClientService).Assembly, typeof(Client).Assembly })
    {
        var xmlPath = Path.Combine(AppContext.BaseDirectory, $"{assembly.GetName().Name}.xml");
        options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
    }
});

var connection = builder.Configuration.GetConnectionString("drycleaning")
    ?? throw new InvalidOperationException("Запустите AppHost или задайте ConnectionStrings__drycleaning.");
builder.Services.AddDbContext<DryCleaningDbContext>(options => options.UseNpgsql(connection));

builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IItemCategoryRepository, ItemCategoryRepository>();
builder.Services.AddScoped<IItemRepository, ItemRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IItemCategoryService, ItemCategoryService>();
builder.Services.AddScoped<IItemService, ItemService>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var database = scope.ServiceProvider.GetRequiredService<DryCleaningDbContext>();
    await database.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
