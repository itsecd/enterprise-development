using System.Net;
using System.Net.Http.Json;
using FitnessGym.Contracts.Dto;

namespace FitnessGym.Tests.Integration;

[Collection("Aspire")]
[Trait("Category", "Integration")]
public class AspireClientTests(AspireFixture fixture)
{
    [Fact]
    public async Task ClientServesBlazorOnDeepLinksAndForwardsApiRequests()
    {
        var token = TestContext.Current.CancellationToken;
        using var client = fixture.CreateHttpClient("client");
        var index = await client.GetStringAsync("/", token);
        const string bootstrap = "_framework/blazor.webassembly.js";
        Assert.Contains($"src=\"{bootstrap}\"", index);
        using var script = await client.GetAsync(bootstrap, token);
        Assert.Equal(HttpStatusCode.OK, script.StatusCode);
        Assert.Equal(index, await client.GetStringAsync("/trainers", token));

        using var api = fixture.CreateHttpClient();
        var name = $"Client test {Guid.NewGuid():N}";
        using var response = await client.PostAsJsonAsync("/api/specializations", new { name }, token);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<SpecializationDto>(token);
        Assert.NotNull(created);
        var path = $"/api/specializations/{created.Id}";
        try
        {
            var stored = await api.GetFromJsonAsync<SpecializationDto>(path, token);
            Assert.Equal(name, stored?.Name);
            using var conflict = await client.PostAsJsonAsync("/api/specializations", new { name }, token);
            Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);
            Assert.Equal("application/problem+json", conflict.Content.Headers.ContentType?.MediaType);
        }
        finally
        {
            using var cleanup = await client.DeleteAsync(path, token);
            Assert.Equal(HttpStatusCode.NoContent, cleanup.StatusCode);
        }
    }
}
