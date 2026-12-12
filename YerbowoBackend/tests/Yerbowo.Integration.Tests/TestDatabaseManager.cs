namespace Yerbowo.Integration.Tests.Infrastructure;

public sealed class TestDatabaseManager : IAsyncDisposable
{
    private readonly string _containerConnectionString;
    private string? _databaseName;

    public TestDatabaseManager(string containerConnectionString)
    {
        _containerConnectionString = containerConnectionString;
    }

    public string ConnectionString { get; private set; } = string.Empty;

    public static async Task EnsureCreatedAsync(IServiceProvider serviceProvider)
    {
        await using var scope = serviceProvider.CreateAsyncScope();

        var context = scope.ServiceProvider
            .GetRequiredService<YerbowoContext>();

        await context.Database.EnsureCreatedAsync();
    }

    public async Task StartAsync()
    {
        _databaseName = "Yerbowo_Test_" + Guid.NewGuid().ToString("N");
        ConnectionString = BuildConnectionString(_databaseName);

        await using var masterConnection = new SqlConnection(BuildConnectionString("master"));
        await masterConnection.OpenAsync();

        await using var createCommand = masterConnection.CreateCommand();
        createCommand.CommandText = $"CREATE DATABASE [{_databaseName}]";

        await createCommand.ExecuteNonQueryAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (string.IsNullOrWhiteSpace(_databaseName))
            return;

        try
        {
            await using var masterConnection = new SqlConnection(BuildConnectionString("master"));
            await masterConnection.OpenAsync();

            await using var dropCommand = masterConnection.CreateCommand();
            dropCommand.CommandText =
                $"ALTER DATABASE [{_databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; " +
                $"DROP DATABASE [{_databaseName}];";

            await dropCommand.ExecuteNonQueryAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error while dropping test database {_databaseName}: {ex.Message}");
        }
    }

    private string BuildConnectionString(string databaseName)
        => new SqlConnectionStringBuilder(_containerConnectionString)
        {
            InitialCatalog = databaseName
        }.ConnectionString;
}
