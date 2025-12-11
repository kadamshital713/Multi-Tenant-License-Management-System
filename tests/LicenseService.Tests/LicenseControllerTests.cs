using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Xunit;

public class LicenseControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    public LicenseControllerTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public async Task Post_Get_Licenses_ReturnsCreatedAndThenList()
    {
        var factory = _factory.WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "test-token");
        client.DefaultRequestHeaders.Add("X-Tenant-ID", "tenant-1");

        var license = new { HolderName = "John Doe", Type = "Professional", ExpiryDate = DateTime.UtcNow.AddYears(1) };
        var content = new StringContent(JsonSerializer.Serialize(license), Encoding.UTF8, "application/json");
        var post = await client.PostAsync("/api/license", content);
        post.EnsureSuccessStatusCode();

        var get = await client.GetAsync("/api/license");
        get.EnsureSuccessStatusCode();
        var body = await get.Content.ReadAsStringAsync();
        Assert.Contains("John Doe", body);
    }
}
