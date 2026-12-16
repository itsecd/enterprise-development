using BeautySalon.WebApp.Components;
using Yarp.ReverseProxy.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddServiceDiscovery();

builder.Services.AddReverseProxy()
    .LoadFromMemory(
        routes: new[]
        {
            new RouteConfig
            {
                RouteId = "api-route",
                ClusterId = "beauty-salon-cluster",
                Match = new RouteMatch { Path = "/api/{**catch-all}" }
            }
        },
        clusters: new[]
        {
            new ClusterConfig
            {
                ClusterId = "beauty-salon-cluster",
                Destinations = new Dictionary<string, DestinationConfig>
                {
                    ["server"] = new() { Address = "https+http://beauty-salon-server" }
                }
            }
        })
    .AddServiceDiscoveryDestinationResolver();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseAntiforgery();
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(BeautySalon.WebApp.Client._Imports).Assembly);

app.MapReverseProxy();

app.Run();