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

    private DatabaseInitializerJob CreateJob()
        => new(ScopeFactory, NullLogger<DatabaseInitializerJob>.Instance);

    private async Task DeleteUsersAsync()
    {
        await using var scope = ScopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<YerbowoContext>();

        context.Users.RemoveRange(context.Users);
        await context.SaveChangesAsync();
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
}
