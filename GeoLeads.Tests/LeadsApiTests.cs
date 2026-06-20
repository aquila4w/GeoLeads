using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace GeoLeads.Tests;

public class LeadsApiTests
{
    // A fresh factory per test class instance -> isolated in-memory DB per test.
    private readonly HttpClient _client;

    public LeadsApiTests()
    {
        _client = new ApiFactory().CreateClient();
    }

    [Fact]
    public async Task GetLeads_ReturnsSeededLeads()
    {
        var leads = await _client.GetFromJsonAsync<List<JsonElement>>("/api/leads");

        Assert.NotNull(leads);
        Assert.NotEmpty(leads);
        Assert.True(leads![0].TryGetProperty("id", out _));
        Assert.True(leads[0].TryGetProperty("name", out _));
        Assert.True(leads[0].TryGetProperty("location", out _));
    }

    [Fact]
    public async Task GetLeadById_ReturnsResolvedStatus()
    {
        var detail = await _client.GetFromJsonAsync<JsonElement>("/api/leads/1");

        Assert.Equal("New", detail.GetProperty("leadStatus").GetString());
    }

    [Fact]
    public async Task PatchLeadStatus_UpdatesStatus_AndPersists()
    {
        var patch = await _client.PatchAsJsonAsync(
            "/api/leads/1/status", new { leadStatusId = 2 });
        Assert.Equal(HttpStatusCode.OK, patch.StatusCode);

        var detail = await _client.GetFromJsonAsync<JsonElement>("/api/leads/1");
        Assert.Equal("Contacted", detail.GetProperty("leadStatus").GetString());
    }
}
