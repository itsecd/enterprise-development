using BeautySalon.Generator;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);

builder.AddNatsClient("nats", options => options with { RetryOnInitialConnect = true });
builder.Services.AddOptions<GeneratorOptions>()
    .BindConfiguration("Generator")
    .Validate(options => Uri.TryCreate(options.ApiBaseUrl, UriKind.Absolute, out var address) &&
        (address.Scheme == "http" || address.Scheme == "https"), "Generator:ApiBaseUrl должен быть адресом API")
    .Validate(options => options.AppointmentCount is >= 1 and <= 365, "Generator:AppointmentCount должен быть от 1 до 365")
    .ValidateOnStart();

builder.Services.AddSingleton(services =>
{
    var options = services.GetRequiredService<IOptions<GeneratorOptions>>().Value;
    return new HttpClient
    {
        BaseAddress = new Uri(options.ApiBaseUrl),
        Timeout = TimeSpan.FromSeconds(15)
    };
});

builder.Services.AddHostedService<AppointmentGenerator>();

await builder.Build().RunAsync();
