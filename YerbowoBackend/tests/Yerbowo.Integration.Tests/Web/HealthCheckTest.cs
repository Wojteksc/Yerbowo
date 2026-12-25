namespace Yerbowo.Integration.Tests.Web;

[Collection(IntegrationTestCollection.Name)]
public class HealthCheckTest(IntegrationTestFixture fixture) : ApiTestBase(fixture)
{
    [Fact]
    public async Task GetHealth_Should_ReturnHealthyWithDatabaseEntry()
    {
        var response = await AnonymousClient.GetAsync("health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        payload.RootElement.GetProperty("status").GetString().Should().Be("Healthy");
        payload.RootElement.GetProperty("entries")
            .TryGetProperty("database", out var database)
            .Should().BeTrue();
        database.GetProperty("status").GetString().Should().Be("Healthy");
    }

    [Fact]
    public async Task GetHealthLive_Should_ReturnHealthyWithoutDatabaseEntry()
    {
        var response = await AnonymousClient.GetAsync("health/live");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        payload.RootElement.GetProperty("status").GetString().Should().Be("Healthy");
        payload.RootElement.GetProperty("entries").EnumerateObject().Should().BeEmpty();
    }

    [Fact]
    public async Task GetHealthReady_Should_ReturnHealthyWithDatabaseEntry()
    {
        var response = await AnonymousClient.GetAsync("health/ready");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        payload.RootElement.GetProperty("status").GetString().Should().Be("Healthy");
        payload.RootElement.GetProperty("entries")
            .TryGetProperty("database", out _)
            .Should().BeTrue();
    }
}
