using Yarp.ReverseProxy.Forwarder;

var builder = WebApplication.CreateBuilder(args);
if (!Uri.TryCreate(builder.Configuration["Api:BaseAddress"], UriKind.Absolute, out var apiAddress)
    || apiAddress.Scheme is not ("http" or "https"))
{
    throw new InvalidOperationException("Укажите адрес API в Api:BaseAddress или запустите приложение через Aspire.");
}

builder.Services.AddHttpForwarder();

var app = builder.Build();

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.MapForwarder("/api/{**path}", apiAddress.AbsoluteUri);
app.MapGet("/health", () => Results.Ok());
app.MapGet("/", () => Results.Redirect("/orders"));
app.MapFallbackToFile("index.html");

await app.RunAsync();
