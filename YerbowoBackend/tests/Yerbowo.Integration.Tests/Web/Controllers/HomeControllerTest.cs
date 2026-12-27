namespace Yerbowo.Integration.Tests.Web.Controllers;

[Collection(IntegrationTestCollection.Name)]
public class HomeControllerTest(IntegrationTestFixture fixture) : ApiTestBase(fixture)
{
    private Guid _bestsellerId;
    private Guid _newsId;
    private Guid _promotionId;

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();

        var categorySeeder = new CategorySeeder(ScopeFactory);
        var subcategorySeeder = new SubcategorySeeder(ScopeFactory);
        var productSeeder = new ProductSeeder(ScopeFactory);

        var categoryId = await categorySeeder.SeedAsync(
            name: "Yerba Mate",
            description: "Test category Yerba Mate",
            image: "yerba-mate.png");

        var subcategoryId = await subcategorySeeder.SeedAsync(
            categoryId: categoryId,
            name: "Klasyczne");

        _bestsellerId = await productSeeder.SeedAsync(
            code: "HOME-BESTSELLER-001",
            name: "Home Bestseller",
            price: 10m,
            state: ProductState.Bestseller,
            subcategoryId: subcategoryId);

        _newsId = await productSeeder.SeedAsync(
            code: "HOME-NEW-001",
            name: "Home New",
            price: 20m,
            state: ProductState.New,
            subcategoryId: subcategoryId);

        _promotionId = await productSeeder.SeedAsync(
            code: "HOME-PROMOTION-001",
            name: "Home Promotion",
            price: 25m,
            oldPrice: 35m,
            state: ProductState.Promotion,
            subcategoryId: subcategoryId);
    }

    [Fact]
    public async Task GetHome_Should_ReturnProductsGroupedByState()
    {
        var home = await Client.GetAsync<RandomProductsDto>("api/home");

        home.Bestsellers.Select(product => product.Id)
            .Should().BeEquivalentTo(new[] { _bestsellerId });
        home.News.Select(product => product.Id)
            .Should().BeEquivalentTo(new[] { _newsId });
        home.Promotions.Select(product => product.Id)
            .Should().BeEquivalentTo(new[] { _promotionId });
    }

    [Fact]
    public async Task GetHome_Should_CacheResult()
    {
        var first = await Client.GetAsync<RandomProductsDto>("api/home");

        await using (var scope = ScopeFactory.CreateAsyncScope())
        {
            var memoryCache = scope.ServiceProvider
                .GetRequiredService<IMemoryCache>();

            memoryCache.TryGetValue("HomeProducts", out var cached).Should().BeTrue();
            cached.Should().BeOfType<RandomProductsDto>();
        }

        var second = await Client.GetAsync<RandomProductsDto>("api/home");

        second.Bestsellers.Select(product => product.Id)
            .Should().BeEquivalentTo(first.Bestsellers.Select(product => product.Id));
        second.News.Select(product => product.Id)
            .Should().BeEquivalentTo(first.News.Select(product => product.Id));
        second.Promotions.Select(product => product.Id)
            .Should().BeEquivalentTo(first.Promotions.Select(product => product.Id));
    }

    [Fact]
    public void Swagger_Should_ExposeBearerSecurityScheme()
    {
        using var scope = ScopeFactory.CreateScope();
        var provider = scope.ServiceProvider
            .GetRequiredService<Swashbuckle.AspNetCore.Swagger.ISwaggerProvider>();

        var document = provider.GetSwagger("v1");

        document.Components!.SecuritySchemes.Should().ContainKey("Bearer");
        document.Security.Should().ContainSingle();
    }

    [Fact]
    public async Task GetHome_Should_ReturnSecurityHeaders()
    {
        var response = await AnonymousClient.GetAsync("api/home");

        response.Headers.GetValues("X-Content-Type-Options").Should().ContainSingle().Which.Should().Be("nosniff");
        response.Headers.GetValues("X-Frame-Options").Should().ContainSingle().Which.Should().Be("SAMEORIGIN");
        response.Headers.GetValues("X-XSS-Protection").Should().ContainSingle().Which.Should().Be("1; mode=block");
        response.Headers.GetValues("Referrer-Policy").Should().ContainSingle().Which.Should().Be("strict-origin-when-cross-origin");
        response.Headers.GetValues("Cross-Origin-Opener-Policy").Should().ContainSingle().Which.Should().Be("same-origin-allow-popups");
    }
}
