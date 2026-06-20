using System.Net;
using Xunit;

namespace GeoLeads.Tests;

public class UsersApiTests
{
    private readonly HttpClient _client;

    public UsersApiTests()
    {
        _client = new ApiFactory().CreateClient();
    }

    [Fact]
    public async Task GetUsers_DoesNotExposePassword()
    {
        var response = await _client.GetAsync("/api/users");
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();

        Assert.DoesNotContain("password", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GetParticipants_ReturnsSeededParticipants()
    {
        var response = await _client.GetAsync("/api/participants");
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();

        Assert.Contains("Alice", body);
        Assert.Contains("bob@example.com", body);
    }

    [Fact]
    public async Task GetLeadStatuses_ReturnsSeededStatuses()
    {
        var response = await _client.GetAsync("/api/lead-statuses");
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();

        Assert.Contains("New", body);
        Assert.Contains("Contacted", body);
        Assert.Contains("Closed", body);
    }
}
