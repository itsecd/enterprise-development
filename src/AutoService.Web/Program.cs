using AutoService.Web.Components;

var builder = WebApplication.CreateBuilder(args);
if (!Uri.TryCreate(builder.Configuration["Api:BaseAddress"], UriKind.Absolute, out var apiAddress) ||
    apiAddress.Scheme is not ("http" or "https"))
{
    throw new InvalidOperationException("Укажите HTTP-адрес API в Api:BaseAddress или запустите приложение через Aspire.");
}

builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();
builder.Services.AddHttpForwarder();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapForwarder("/api/{**path}", apiAddress.AbsoluteUri);
app.MapStaticAssets();
app.MapGet("/health", () => Results.Ok());
app.MapGet("/", () => Results.Redirect("/orders"));
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(AutoService.Web.Client._Imports).Assembly);

app.Run();
