namespace Yerbowo.Integration.Tests.Web;

public abstract class ApiTestBase : IAsyncLifetime
{
    private readonly IntegrationTestFixture _fixture;
    private readonly TestDatabaseManager _databaseManager;
    private readonly string _environment;

    private WebApplicationFactory<Startup> _webApplicationFactory = null!;

    protected HttpClient Client { get; private set; } = null!;

    protected HttpClient AnonymousClient { get; private set; } = null!;

    protected IServiceScopeFactory ScopeFactory { get; private set; } = null!;

    protected string DatabaseConnectionString => _databaseManager.ConnectionString;

    protected FakeEmailClient EmailClient { get; private set; } = null!;

    public User User { get; private set; } = null!;

    protected ApiTestBase(IntegrationTestFixture fixture)
    {
        _fixture = fixture;
        _databaseManager = new TestDatabaseManager(fixture.DatabaseConnectionString);
        _environment = "Test";
#if DEBUG
        _environment = "Development";
#endif
    }

    public virtual async Task InitializeAsync()
    {
        await _databaseManager.StartAsync();

        _webApplicationFactory = TestHostFactory.Create(
            _fixture.BaseFactory,
            _environment,
            ConfigureAppConfiguration);

        _ = _webApplicationFactory.Server;

        ScopeFactory = _webApplicationFactory.Services
            .GetRequiredService<IServiceScopeFactory>();

        EmailClient = _webApplicationFactory.Services
            .GetRequiredService<FakeEmailClient>();

        await TestDatabaseManager.MigrateAsync(_webApplicationFactory.Services);

        var userSeeder = new UserSeeder(ScopeFactory);
        await userSeeder.SeedAsync();

        User = await GetUserAsync(UserSeeder.DefaultEmail);

        AnonymousClient = CreateHttpClient();
        Client = CreateHttpClient();

        await AuthenticateAsync(Client);
    }

    public async Task DisposeAsync()
    {
        Client?.Dispose();
        AnonymousClient?.Dispose();

        if (_webApplicationFactory is not null)
            await _webApplicationFactory.DisposeAsync();

        await _databaseManager.DisposeAsync();
    }

    protected virtual void ConfigureAppConfiguration(IConfigurationBuilder configuration)
    {
        if (_environment == "Test")
        {
            LoadEnvOrSystemVariables(configuration);

            if (ShouldUseAzureKeyVault)
            {
                configuration.AddAzureKeyVault();
            }
        }

        // Added last on purpose: test overrides must always win over .env and Key Vault.
        configuration.AddInMemoryCollection(GetTestConfiguration());
    }

    /// <summary>
    /// Key Vault is opt-in for tests via USE_AZURE_KEYVAULT_IN_TESTS so CI does not depend on external Azure access.
    /// </summary>
    private static bool ShouldUseAzureKeyVault =>
        string.Equals(
            Environment.GetEnvironmentVariable("USE_AZURE_KEYVAULT_IN_TESTS"),
            "true",
            StringComparison.OrdinalIgnoreCase);

    private Dictionary<string, string?> GetTestConfiguration() => new()
    {
        ["ConnectionStrings:DefaultConnection"] = _databaseManager.ConnectionString,
        ["App:BaseUrl"] = "http://localhost",
        ["App:CorsOrigins"] = "http://localhost",
        ["Jwt:Issuer"] = "integration-tests",
        ["Jwt:Audience"] = "integration-tests",
        ["Jwt:Key"] = "integration-tests-signing-key-0123456789abcdefghijklmnopqrstuvwxyz-ABCDEF",
        ["Jwt:Expiry"] = "01:00:00",
        ["Authentication:Google:ClientId"] = "integration-tests-google-client",
        ["Authentication:Google:ClientSecret"] = "integration-tests-google-secret",
        ["Authentication:Facebook:ClientId"] = "integration-tests-facebook-client",
        ["Authentication:Facebook:ClientSecret"] = "integration-tests-facebook-secret",
        ["EmailSettings:Provider"] = "SendGrid",
        ["EmailSettings:SenderEmail"] = "integration-tests@yerbowo.local",
        ["EmailSettings:SenderName"] = "Yerbowo Integration Tests",
        ["EmailSettings:SendGrid:TemplateIds:RegistrationConfirmationTemplate"] = "test-registration-confirmation",
        ["EmailSettings:SendGrid:TemplateIds:NewsletterInvitationTemplate"] = "test-newsletter-invitation",
        ["EmailSettings:SendGrid:TemplateIds:NewsletterCouponTemplate"] = "test-newsletter-coupon",
    };

    private static void LoadEnvOrSystemVariables(IConfigurationBuilder configuration)
    {
        string envFilePath = GetEnvFilePath();

        if (File.Exists(envFilePath))
        {
            DotNetEnv.Env.Load(envFilePath);
        }
        else
        {
            configuration.AddEnvironmentVariables();
        }
    }

    private static string GetEnvFilePath()
    {
        string root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../"));

        return Path.Combine(root, ".env");
    }

    protected HttpClient CreateHttpClient()
    {
        var client = _webApplicationFactory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        client.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        return client;
    }

    private async Task AuthenticateAsync(HttpClient client)
    {
        var loginCommand = new LoginCommand
        {
            Email = User.Email,
            Password = UserSeeder.DefaultPassword
        };

        await AuthHelper.LoginAsync(client, loginCommand);
    }

    protected async Task<HttpClient> CreateAuthenticatedClientAsync(string email, string password)
    {
        var client = CreateHttpClient();

        try
        {
            var loginCommand = new LoginCommand
            {
                Email = email,
                Password = password
            };

            await AuthHelper.LoginAsync(client, loginCommand);

            return client;
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    protected async Task<Guid> SeedUserAsync(
        string email,
        string password = UserSeeder.DefaultPassword,
        string role = "user")
    {
        var userSeeder = new UserSeeder(ScopeFactory);

        return await userSeeder.SeedAsync(
            email: email,
            password: password,
            role: role);
    }

    private async Task<User> GetUserAsync(string email)
    {
        await using var scope = ScopeFactory.CreateAsyncScope();

        var userRepository = scope.ServiceProvider
            .GetRequiredService<IUserRepository>();

        return await userRepository.GetActiveByEmailAsync(email)
            ?? throw new InvalidOperationException($"Test user '{email}' was not seeded.");
    }
}
