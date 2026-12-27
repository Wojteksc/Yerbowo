using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Yerbowo.Integration.Tests.BackgroundJobs;

[Collection(IntegrationTestCollection.Name)]
public class DatabaseInitializerJobTest(IntegrationTestFixture fixture) : ApiTestBase(fixture)
{
    [Fact]
    public async Task StartAsync_Should_SeedReferenceData_And_BeIdempotent()
    {
        await DeleteUsersAsync();

        var job = CreateJob();
        await job.StartAsync(CancellationToken.None);

        await AssertSeededDataAsync();

        await job.StartAsync(CancellationToken.None);

        await AssertSeededDataAsync();
    }

    [Fact]
    public async Task StartAsync_Should_Retry_WhenTransientFailureOccurs_AndContinueWithFreshScope()
    {
        await DeleteUsersAsync();

        var scopeFactory = new FailingScopeFactory(ScopeFactory, failuresToSimulate: 1);
        var job = new DatabaseInitializerJob(
            scopeFactory,
            NullLogger<DatabaseInitializerJob>.Instance,
            new ImmediateTimeProvider());

        await job.StartAsync(CancellationToken.None);

        scopeFactory.Attempts.Should().Be(2);
        await AssertSeededDataAsync();
    }

    [Fact]
    public async Task StartAsync_Should_Throw_WhenAllAttemptsFailWithTransientErrors()
    {
        var scopeFactory = new FailingScopeFactory(ScopeFactory, failuresToSimulate: 6);
        var job = new DatabaseInitializerJob(
            scopeFactory,
            NullLogger<DatabaseInitializerJob>.Instance,
            new ImmediateTimeProvider());

        Func<Task> act = () => job.StartAsync(CancellationToken.None);

        await act.Should().ThrowAsync<TimeoutException>()
            .WithMessage("Simulated transient database initialization failure.");
        scopeFactory.Attempts.Should().Be(6);
    }

    [Fact]
    public async Task StartAsync_Should_NotRetry_WhenErrorIsNotTransient()
    {
        var scopeFactory = new FailingScopeFactory(
            ScopeFactory,
            failuresToSimulate: int.MaxValue,
            () => new InvalidOperationException("Simulated non-transient database initialization failure."));
        var job = new DatabaseInitializerJob(
            scopeFactory,
            NullLogger<DatabaseInitializerJob>.Instance,
            new ImmediateTimeProvider());

        Func<Task> act = () => job.StartAsync(CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Simulated non-transient database initialization failure.");
        scopeFactory.Attempts.Should().Be(1);
    }

    [Fact]
    public async Task StartAsync_Should_RollbackPartialSeed_AndSeedFullyOnRetry_WhenFailureOccursDuringSeeding()
    {
        await DeleteUsersAsync();

        IPasswordManager passwordManager;
        await using (var scope = ScopeFactory.CreateAsyncScope())
        {
            passwordManager = scope.ServiceProvider.GetRequiredService<IPasswordManager>();
        }

        var interceptor = new FailOnceSaveChangesInterceptor(failOnSaveNumber: 2);
        await using ServiceProvider provider = CreateInitializerServiceProvider(interceptor, passwordManager);
        var timeProvider = new ManualTimeProvider();
        var job = new DatabaseInitializerJob(
            provider.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<DatabaseInitializerJob>.Instance,
            timeProvider);

        Task startTask = job.StartAsync(CancellationToken.None);

        TimeSpan retryDelay = await timeProvider.WaitForNextTimerAsync(TimeSpan.FromSeconds(5));
        (retryDelay >= TimeSpan.FromSeconds(1.6) && retryDelay <= TimeSpan.FromSeconds(2))
            .Should().BeTrue();

        await AssertDatabaseIsEmptyAsync();
        interceptor.FailureCount.Should().Be(1);

        await timeProvider.DriveUntilCompletedAsync(startTask, TimeSpan.FromSeconds(5));

        interceptor.SaveChangesCalls.Should().BeGreaterThan(2);
        await AssertSeededDataAsync();
    }

    [Fact]
    public async Task StartAsync_Should_Cancel_WhenCancelledDuringRetryDelay()
    {
        var scopeFactory = new FailingScopeFactory(ScopeFactory, failuresToSimulate: int.MaxValue);
        var timeProvider = new ManualTimeProvider();
        var job = new DatabaseInitializerJob(
            scopeFactory,
            NullLogger<DatabaseInitializerJob>.Instance,
            timeProvider);
        using var cts = new CancellationTokenSource();

        Task startTask = job.StartAsync(cts.Token);

        TimeSpan retryDelay = await timeProvider.WaitForNextTimerAsync(TimeSpan.FromSeconds(5));
        (retryDelay >= TimeSpan.FromSeconds(1.6) && retryDelay <= TimeSpan.FromSeconds(2))
            .Should().BeTrue();

        cts.Cancel();

        Func<Task> act = () => startTask;
        await act.Should().ThrowAsync<OperationCanceledException>();
        scopeFactory.Attempts.Should().Be(1);
    }

    private DatabaseInitializerJob CreateJob()
        => new(ScopeFactory, NullLogger<DatabaseInitializerJob>.Instance, TimeProvider.System);

    private ServiceProvider CreateInitializerServiceProvider(
        SaveChangesInterceptor interceptor,
        IPasswordManager passwordManager)
    {
        var services = new ServiceCollection();
        services.AddSingleton(passwordManager);
        services.AddDbContext<YerbowoContext>(options => options
            .AddInterceptors(interceptor)
            .UseSqlServer(DatabaseConnectionString));

        return services.BuildServiceProvider();
    }

    private async Task DeleteUsersAsync()
    {
        await using var scope = ScopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<YerbowoContext>();

        context.Users.RemoveRange(context.Users);
        await context.SaveChangesAsync();
    }

    private async Task AssertDatabaseIsEmptyAsync()
    {
        await using var scope = ScopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<YerbowoContext>();

        (await context.Users.CountAsync()).Should().Be(0);
        (await context.Categories.CountAsync()).Should().Be(0);
        (await context.Subcategories.CountAsync()).Should().Be(0);
        (await context.Products.CountAsync()).Should().Be(0);
        (await context.Addresses.CountAsync()).Should().Be(0);
        (await context.Orders.CountAsync()).Should().Be(0);
        (await context.OrderItems.CountAsync()).Should().Be(0);
    }

    private async Task AssertSeededDataAsync()
    {
        await using var scope = ScopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<YerbowoContext>();

        (await context.Users.CountAsync()).Should().Be(3);
        (await context.Categories.CountAsync()).Should().Be(5);
        (await context.Subcategories.CountAsync()).Should().Be(22);
        (await context.Products.CountAsync()).Should().Be(22);
        (await context.Addresses.CountAsync()).Should().Be(3);
        (await context.Orders.CountAsync()).Should().Be(5);
        (await context.OrderItems.CountAsync()).Should().Be(20);

        (await context.Products.CountAsync(product => product.State == ProductState.Bestseller))
            .Should().Be(6);
        (await context.Products.CountAsync(product => product.State == ProductState.New))
            .Should().Be(4);
        (await context.Products.CountAsync(product => product.State == ProductState.Promotion))
            .Should().Be(4);
    }

    private sealed class FailingScopeFactory(
        IServiceScopeFactory innerScopeFactory,
        int failuresToSimulate,
        Func<Exception>? exceptionFactory = null) : IServiceScopeFactory
    {
        private int attempts;

        public int Attempts => Volatile.Read(ref attempts);

        public IServiceScope CreateScope()
        {
            if (Interlocked.Increment(ref attempts) <= failuresToSimulate)
            {
                throw exceptionFactory?.Invoke()
                    ?? new TimeoutException("Simulated transient database initialization failure.");
            }

            return innerScopeFactory.CreateScope();
        }
    }

    private sealed class FailOnceSaveChangesInterceptor(int failOnSaveNumber) : SaveChangesInterceptor
    {
        private int saveChangesCalls;
        private int failureCount;

        public int SaveChangesCalls => Volatile.Read(ref saveChangesCalls);

        public int FailureCount => Volatile.Read(ref failureCount);

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            int callNumber = Interlocked.Increment(ref saveChangesCalls);

            if (callNumber == failOnSaveNumber)
            {
                Interlocked.Increment(ref failureCount);
                throw new TimeoutException("Simulated transient database failure during seeding.");
            }

            return ValueTask.FromResult(result);
        }
    }
}
