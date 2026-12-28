namespace Yerbowo.Integration.Tests.Web.Controllers;

[Collection(IntegrationTestCollection.Name)]
public class ProductsControllerTest(IntegrationTestFixture fixture) : ApiTestBase(fixture)
{
    private Guid _classicSubcategoryId;

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();

        var categorySeeder = new CategorySeeder(ScopeFactory);
        var subcategorySeeder = new SubcategorySeeder(ScopeFactory);
        var productSeeder = new ProductSeeder(ScopeFactory);

        var yerbaMateCategoryId = await categorySeeder.SeedAsync(
            name: "Yerba Mate",
            description: "Test category Yerba Mate",
            image: "yerba-mate.png");

        _classicSubcategoryId = await subcategorySeeder.SeedAsync(
            categoryId: yerbaMateCategoryId,
            name: "Klasyczne");

        await productSeeder.SeedAsync(
            code: "PRODUCT-PAGING-001",
            name: "Product Paging 1",
            price: 10m,
            subcategoryId: _classicSubcategoryId);

        await productSeeder.SeedAsync(
            code: "PRODUCT-PAGING-002",
            name: "Product Paging 2",
            price: 20m,
            subcategoryId: _classicSubcategoryId);

        await productSeeder.SeedAsync(
            code: "PRODUCT-PAGING-003",
            name: "Product Paging 3",
            price: 30m,
            subcategoryId: _classicSubcategoryId);
    }

    [Fact]
    public async Task GetProductsByPaging_Should_ReturnPageAndPaginationHeader()
    {
        const int pageSize = 2;

        var response = await Client.GetAsync(
            $"api/products?category=yerba-mate&subcategory=klasyczne&pageNumber=1&pageSize={pageSize}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var products = await response.ReadAsAsync<List<ProductCardDto>>();

        products.Should().HaveCount(pageSize);
        products.Should().OnlyContain(product =>
            product.CategorySlug == "yerba-mate" &&
            product.SubcategorySlug == "klasyczne");

        var pagination = GetPagination(response);

        pagination.CurrentPage.Should().Be(1);
        pagination.ItemsPerPage.Should().Be(pageSize);
        pagination.TotalCount.Should().Be(3);
        pagination.TotalPages.Should().Be(2);
    }

    [Fact]
    public async Task GetProductBySlug_Should_ReturnProductDetails()
    {
        var product = await Client.GetAsync<ProductDetailsDto>("api/products/product-paging-2");

        product.Name.Should().Be("Product Paging 2");
        product.Price.Should().Be(20m);
        product.OldPrice.Should().Be(20m);
        product.Category.Should().Be("Yerba Mate");
        product.Subcategory.Should().Be("Klasyczne");
    }

    [Fact]
    public async Task GetMissingProductBySlug_Should_ReturnBadRequest()
    {
        var response = await Client.GetAsync("api/products/missing-product");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("product_not_found");
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(-1, 20)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    [InlineData(1, 101)]
    [InlineData(int.MaxValue, 20)]
    public async Task Search_Should_RejectInvalidPagination(int pageNumber, int pageSize)
    {
        var response = await Client.GetAsync($"api/products?search=Paging&pageNumber={pageNumber}&pageSize={pageSize}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task BrowseAsync_Should_RespectCancellationBeforeQueryingProducts()
    {
        await using var scope = ScopeFactory.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<IProductRepository>();
        var cancelled = new System.Threading.CancellationToken(canceled: true);

        var browse = () => repository.BrowseAsync(1, 10, null, null, "Paging", cancelled);

        await browse.Should().ThrowAsync<OperationCanceledException>();
    }

    [Fact]
    public async Task Search_Should_ExcludeRemovedProductsFromResultsAndTotal()
    {
        var product = await Client.GetAsync<ProductDetailsDto>("api/products/product-paging-3");
        var deleted = await Client.DeleteAsync($"api/products/{product.Id}");
        deleted.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var response = await AnonymousClient.GetAsync("api/products?search=Paging&pageSize=100");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var products = await response.ReadAsAsync<List<ProductCardDto>>();
        products.Select(p => p.Name).Should().BeEquivalentTo("Product Paging 1", "Product Paging 2");
        GetPagination(response).TotalCount.Should().Be(2);

        await using var scope = ScopeFactory.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<IProductRepository>();
        (await repository.GetAsync("product-paging-3")).Should().BeNull();
    }

    [Theory]
    [InlineData("%20pAGING%202%20")]
    [InlineData("paging-002")]
    public async Task Search_Should_MatchNameOrCodeBeforePaging(string term)
    {
        var response = await Client.GetAsync($"api/products?search={term}&pageSize=1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var products = await response.ReadAsAsync<List<ProductCardDto>>();
        products.Should().ContainSingle().Which.Name.Should().Be("Product Paging 2");
        GetPagination(response).TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task Search_Should_ReturnEmptyPageForLiteralWildcard()
    {
        var response = await Client.GetAsync("api/products?search=%25");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.ReadAsAsync<List<ProductCardDto>>()).Should().BeEmpty();
        GetPagination(response).TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task Search_Should_RejectBlankTermWithoutCategory()
    {
        var response = await Client.GetAsync("api/products?search=%20%20");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetProductsWithoutCategory_Should_ReturnBadRequest()
    {
        var response = await Client.GetAsync("api/products?subcategory=klasyczne");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetProductsByCategoryWithoutSubcategory_Should_ReturnProductsFromAllSubcategories()
    {
        var categorySeeder = new CategorySeeder(ScopeFactory);
        var subcategorySeeder = new SubcategorySeeder(ScopeFactory);
        var productSeeder = new ProductSeeder(ScopeFactory);

        var yerbaMateCategoryId = await categorySeeder.SeedAsync(
            name: "Yerba Mate",
            description: "Test category Yerba Mate",
            image: "yerba-mate.png");
        var mocneSubcategoryId = await subcategorySeeder.SeedAsync(
            categoryId: yerbaMateCategoryId,
            name: "Mocne");

        await productSeeder.SeedAsync(
            code: "PRODUCT-PAGING-004",
            name: "Product Paging 4",
            price: 40m,
            subcategoryId: mocneSubcategoryId);

        var response = await Client.GetAsync(
            "api/products?category=yerba-mate&pageNumber=1&pageSize=20");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var products = await response.ReadAsAsync<List<ProductCardDto>>();

        products.Should().HaveCount(4);
        products.Should().OnlyContain(product => product.CategorySlug == "yerba-mate");
        products.Select(product => product.SubcategorySlug).Distinct()
            .Should().BeEquivalentTo(new[] { "klasyczne", "mocne" });

        var pagination = GetPagination(response);

        pagination.CurrentPage.Should().Be(1);
        pagination.ItemsPerPage.Should().Be(20);
        pagination.TotalCount.Should().Be(4);
        pagination.TotalPages.Should().Be(1);
    }

    [Fact]
    public async Task GetProductsSecondPage_Should_ReturnRemainingProducts()
    {
        const int pageSize = 2;

        var response = await Client.GetAsync(
            $"api/products?category=yerba-mate&subcategory=klasyczne&pageNumber=2&pageSize={pageSize}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var products = await response.ReadAsAsync<List<ProductCardDto>>();

        products.Should().ContainSingle();
        products[0].Name.Should().Be("Product Paging 1");

        var pagination = GetPagination(response);

        pagination.CurrentPage.Should().Be(2);
        pagination.TotalCount.Should().Be(3);
        pagination.TotalPages.Should().Be(2);
    }

    [Fact]
    public async Task CreateProduct_AsAdmin_Should_CreateProduct()
    {
        var command = CreateProductCommand();

        var response = await Client.SendJsonAsync(
            HttpMethod.Post,
            $"api/users/{User.Id}/products",
            command);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var productId = await response.ReadAsAsync<Guid>();

        productId.Should().NotBeEmpty();

        var product = await Client.GetAsync<ProductDetailsDto>(
            $"api/products/{command.Name.ToSlug()}");

        product.Id.Should().Be(productId);
        product.Name.Should().Be(command.Name);
        product.Code.Should().Be(command.Code);
        product.Price.Should().Be(command.Price);
        product.Stock.Should().Be(command.Stock);
        product.State.Should().Be(command.State);
    }

    [Fact]
    public async Task CreateProduct_WithExistingName_Should_ReturnBadRequest()
    {
        var command = CreateProductCommand(name: "Product Paging 1");

        var response = await Client.SendJsonAsync(
            HttpMethod.Post,
            $"api/users/{User.Id}/products",
            command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("product_name_is_already_exists");
    }

    [Fact]
    public async Task UpdateProduct_AsAdmin_Should_UpdateProduct()
    {
        var product = await Client.GetAsync<ProductDetailsDto>("api/products/product-paging-2");

        var command = new ChangeProductCommand
        {
            Id = product.Id,
            SubcategoryId = _classicSubcategoryId,
            Code = product.Code,
            Name = "Product Paging 2 Updated",
            Description = product.Description,
            Price = 25m,
            Stock = 15,
            State = ProductState.Bestseller,
            Image = product.Image
        };

        var response = await Client.SendJsonAsync(
            HttpMethod.Put,
            $"api/products/{product.Id}",
            command);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var updated = await Client.GetAsync<ProductDetailsDto>(
            "api/products/product-paging-2-updated");

        updated.Id.Should().Be(product.Id);
        updated.Name.Should().Be(command.Name);
        updated.Price.Should().Be(command.Price);
        updated.Stock.Should().Be(command.Stock);
        updated.State.Should().Be(command.State);
    }

    [Fact]
    public async Task UpdateProduct_WithMismatchedRouteAndBodyId_Should_ReturnBadRequest()
    {
        var product = await Client.GetAsync<ProductDetailsDto>("api/products/product-paging-2");

        var command = new ChangeProductCommand
        {
            Id = Guid.NewGuid(),
            SubcategoryId = _classicSubcategoryId,
            Code = product.Code,
            Name = "Mismatched Product",
            Description = product.Description,
            Price = 25m,
            Stock = 15,
            State = ProductState.None,
            Image = product.Image
        };

        var response = await Client.SendJsonAsync(
            HttpMethod.Put,
            $"api/products/{product.Id}",
            command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task RemoveProduct_AsAdmin_Should_RemoveProduct()
    {
        var product = await Client.GetAsync<ProductDetailsDto>("api/products/product-paging-3");

        var response = await Client.DeleteAsync($"api/products/{product.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getResponse = await Client.GetAsync("api/products/product-paging-3");

        getResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task RemoveMissingProduct_Should_ReturnBadRequest()
    {
        var response = await Client.DeleteAsync($"api/products/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("product_not_found");
    }

    [Fact]
    public async Task ProductAdminEndpoints_Should_ReturnUnauthorized_ForAnonymous()
    {
        var postResponse = await AnonymousClient.SendJsonAsync(
            HttpMethod.Post,
            $"api/users/{User.Id}/products",
            CreateProductCommand());

        var putResponse = await AnonymousClient.SendJsonAsync(
            HttpMethod.Put,
            $"api/products/{Guid.NewGuid()}",
            new ChangeProductCommand { Id = Guid.NewGuid() });

        var deleteResponse = await AnonymousClient.DeleteAsync(
            $"api/products/{Guid.NewGuid()}");

        postResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        putResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ProductAdminEndpoints_Should_ReturnForbidden_ForRegularUser()
    {
        string email = $"regular-products-{Guid.NewGuid()}@testemail.com";

        await SeedUserAsync(email, role: "user");

        using var regularUserClient = await CreateAuthenticatedClientAsync(
            email,
            UserSeeder.DefaultPassword);

        var postResponse = await regularUserClient.SendJsonAsync(
            HttpMethod.Post,
            $"api/users/{User.Id}/products",
            CreateProductCommand());

        var putResponse = await regularUserClient.SendJsonAsync(
            HttpMethod.Put,
            $"api/products/{Guid.NewGuid()}",
            new ChangeProductCommand { Id = Guid.NewGuid() });

        var deleteResponse = await regularUserClient.DeleteAsync(
            $"api/products/{Guid.NewGuid()}");

        postResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        putResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private CreateProductCommand CreateProductCommand(string name = "Admin Product") => new()
    {
        SubcategoryId = _classicSubcategoryId,
        Code = $"ADMIN-{Guid.NewGuid():N}",
        Name = name,
        Description = "Product created by an admin test",
        Price = 49.99m,
        Stock = 7,
        State = ProductState.New,
        Image = "admin-product.jpg"
    };

    private static Pagination GetPagination(HttpResponseMessage response)
    {
        string json = response.Headers.GetValues("Pagination").Single();

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        return new Pagination(
            root.GetProperty("CurrentPage").GetInt32(),
            root.GetProperty("ItemsPerPage").GetInt32(),
            root.GetProperty("TotalItems").GetInt32(),
            root.GetProperty("TotalPages").GetInt32());
    }

    private sealed record Pagination(
        int CurrentPage,
        int ItemsPerPage,
        int TotalCount,
        int TotalPages);
}
