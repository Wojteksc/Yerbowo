namespace Yerbowo.Integration.Tests.Infrastructure;

[CollectionDefinition(Name)]
public sealed class IntegrationTestCollection : ICollectionFixture<IntegrationTestFixture>
{
    public const string Name = "Integration tests";
}

public sealed class IntegrationTestFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _databaseContainer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
        .WithCleanUp(true)
        .WithName($"sql-server-integration-test-{Guid.NewGuid()}")
        .Build();

    private readonly WebApplicationFactory<Startup> _baseFactory = new();

    public string DatabaseConnectionString => _databaseContainer.GetConnectionString();

    public WebApplicationFactory<Startup> BaseFactory => _baseFactory;

    public async Task InitializeAsync()
    {
        await _databaseContainer.StartAsync();
    }

    public async Task DisposeAsync()
    {
        _baseFactory.Dispose();
        await _databaseContainer.StopAsync();
        await _databaseContainer.DisposeAsync();
    }
}
