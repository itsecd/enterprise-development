using AutoService.Api;
using AutoService.Application;
using AutoService.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAutoServiceApplication();
builder.Services.AddAutoServiceApi();
builder.AddAutoServicePersistence();

var app = builder.Build();

app.MapAutoServiceApi();

await app.RunAsync();
