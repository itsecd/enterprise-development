using AutoService.Api;
using AutoService.Application;
using AutoService.Persistence;
using AutoService.Messaging;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAutoServiceApplication();
builder.Services.AddAutoServiceApi();
builder.AddAutoServicePersistence();
builder.AddAutoServiceMessaging();

var app = builder.Build();

app.MapAutoServiceApi();

await app.RunAsync();
