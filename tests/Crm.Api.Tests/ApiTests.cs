using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Crm.Api.Tests;

public sealed class ApiTests : IDisposable
{
    // Random per run, so no credential is stored in the repository.
    private readonly string _password = Guid.NewGuid().ToString("N");
    private readonly string _db = Path.Combine(Path.GetTempPath(), $"crm-{Guid.NewGuid():N}.db");
    private readonly WebApplicationFactory<Program> _factory;

    public ApiTests()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.UseSetting("ConnectionStrings:Crm", $"Data Source={_db};Pooling=False");
            b.UseSetting("Jwt:Key", Guid.NewGuid().ToString("N"));
            b.UseSetting("Seed:AdminPassword", _password);
            b.UseSetting("Seed:SalesPassword", _password);
        });
    }

    private record Login(string Token);
    private record Created(int Id);

    private async Task<HttpClient> ClientFor(string email)
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password = _password });
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Login failed: {(int)response.StatusCode} {await response.Content.ReadAsStringAsync()}");
        var login = await response.Content.ReadFromJsonAsync<Login>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
        return client;
    }

    private static object Customer(string email) => new { name = "Asha Patel", email, status = "Lead" };

    [Fact]
    public async Task Customers_require_a_token()
    {
        var response = await _factory.CreateClient().GetAsync("/api/customers");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Invalid_email_is_rejected()
    {
        var client = await ClientFor("sales@crm.local");
        var response = await client.PostAsJsonAsync("/api/customers", Customer("not-an-email"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Duplicate_email_is_a_conflict()
    {
        var client = await ClientFor("sales@crm.local");
        await client.PostAsJsonAsync("/api/customers", Customer("asha@example.com"));
        var response = await client.PostAsJsonAsync("/api/customers", Customer("asha@example.com"));
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Only_an_admin_can_delete()
    {
        var sales = await ClientFor("sales@crm.local");
        var response = await sales.PostAsJsonAsync("/api/customers", Customer("ravi@example.com"));
        var created = await response.Content.ReadFromJsonAsync<Created>();

        var forbidden = await sales.DeleteAsync($"/api/customers/{created!.Id}");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);

        var admin = await ClientFor("admin@crm.local");
        var deleted = await admin.DeleteAsync($"/api/customers/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
    }

    public void Dispose()
    {
        _factory.Dispose();
        File.Delete(_db);
    }
}
