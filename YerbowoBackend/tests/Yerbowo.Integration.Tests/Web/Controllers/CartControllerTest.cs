namespace Yerbowo.Integration.Tests.Web.Controllers;

[Collection(IntegrationTestCollection.Name)]
public class CartControllerTest(IntegrationTestFixture fixture) : ApiTestBase(fixture)
{
    private TestProducts _products = null!;

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();

        var productSeeder = new ProductSeeder(ScopeFactory);

        _products = new TestProducts(
            AddProduct: await productSeeder.SeedAsync(
                code: "CART-TEST-001",
                name: "Cart Test Product 1",
                price: 29.99m),

            RemoveProduct: await productSeeder.SeedAsync(
                code: "CART-TEST-002",
                name: "Cart Test Product 2",
                price: 39.99m),

            MultipleQuantity: await productSeeder.SeedAsync(
                code: "CART-TEST-003",
                name: "Cart Test Product 3",
                price: 19.99m),

            DeleteAll: await productSeeder.SeedAsync(
                code: "CART-TEST-004",
                name: "Cart Test Product 4",
                price: 49.99m),

            DifferentQuantities: await productSeeder.SeedAsync(
                code: "CART-TEST-005",
                name: "Cart Test Product 5",
                price: 59.99m),

            UpdateProduct: await productSeeder.SeedAsync(
                code: "CART-TEST-006",
                name: "Cart Test Product 6",
                price: 69.99m),

            RemoveStatusCode: await productSeeder.SeedAsync(
                code: "CART-TEST-007",
                name: "Cart Test Product 7",
                price: 79.99m),

            OverStock: await productSeeder.SeedAsync(
                code: "CART-TEST-008",
                name: "Cart Test Product 8",
                price: 89.99m)
        );
    }

    [Fact]
    public async Task GetCart_Should_ReturnEmptyCart()
    {
        var cart = await GetCartAsync();

        cart.Items.Should().BeEmpty();
        cart.Sum.Should().Be(0m);
        cart.TotalItems.Should().Be(0);
    }

    [Fact]
    public async Task AddProduct_Should_ReturnCartWithProduct()
    {
        var response = await PostAsync(_products.AddProduct, quantity: 1);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var cart = await GetCartAsync();

        cart.Items.Should().ContainSingle();
        cart.Items[0].Product.Id.Should().Be(_products.AddProduct);
        cart.Items[0].Quantity.Should().Be(1);
        cart.TotalItems.Should().Be(1);
        cart.Sum.Should().Be(29.99m);
    }

    [Fact]
    public async Task AddTwoProducts_And_RemoveOneProduct_Should_ReturnOneProduct()
    {
        await PostAsync(_products.AddProduct, quantity: 1);
        await PostAsync(_products.RemoveProduct, quantity: 3);

        await DeleteAsync(_products.AddProduct);

        var cart = await GetCartAsync();

        cart.Items.Should().ContainSingle();
        cart.Items[0].Product.Id.Should().Be(_products.RemoveProduct);
        cart.Items[0].Quantity.Should().Be(3);
        cart.TotalItems.Should().Be(3);
        cart.Sum.Should().Be(119.97m);
    }

    [Fact]
    public async Task AddThreeTheSameProducts_Should_ReturnThreeQuantity()
    {
        const int quantity = 1;
        const int total = 3;

        await PostAsync(_products.MultipleQuantity, quantity);
        await PostAsync(_products.MultipleQuantity, quantity);
        await PostAsync(_products.MultipleQuantity, quantity);

        var cart = await GetCartAsync();

        cart.Items.Should().ContainSingle();
        cart.Items[0].Quantity.Should().Be(total);
        cart.TotalItems.Should().Be(total);
        cart.Sum.Should().Be(59.97m);
    }

    [Fact]
    public async Task AddTheSameThreeProducts_And_DeleteThem_Should_ReturnEmptyCart()
    {
        const int quantity = 1;

        await PostAsync(_products.DeleteAll, quantity);
        await PostAsync(_products.DeleteAll, quantity);
        await PostAsync(_products.DeleteAll, quantity);

        await DeleteAsync(_products.DeleteAll);

        var cart = await GetCartAsync();

        cart.Items.Should().BeEmpty();
        cart.TotalItems.Should().Be(0);
        cart.Sum.Should().Be(0m);
    }

    [Fact]
    public async Task AddTheSameProductManyTimesWithDifferentQuantities_ShouldReturnCorrectQuantity()
    {
        const int firstQuantity = 3;
        const int secondQuantity = 2;
        const int thirdQuantity = 5;
        const int totalQuantity = firstQuantity + secondQuantity + thirdQuantity;

        await PostAsync(_products.DifferentQuantities, firstQuantity);
        await PostAsync(_products.DifferentQuantities, secondQuantity);
        await PostAsync(_products.DifferentQuantities, thirdQuantity);

        var cart = await GetCartAsync();

        cart.Items.Should().ContainSingle();
        cart.Items[0].Quantity.Should().Be(totalQuantity);
        cart.TotalItems.Should().Be(totalQuantity);
        cart.Sum.Should().Be(599.90m);
    }

    [Fact]
    public async Task UpdateProduct_Should_UpdateQuantity()
    {
        const int expectedQuantity = 4;

        await PostAsync(_products.UpdateProduct, 3);
        await PutAsync(_products.UpdateProduct, expectedQuantity);

        var cart = await GetCartAsync();

        cart.Items.Should().ContainSingle();
        cart.Items[0].Quantity.Should().Be(expectedQuantity);
        cart.TotalItems.Should().Be(expectedQuantity);
        cart.Sum.Should().Be(279.96m);
    }

    [Fact]
    public async Task RemoveProduct_Should_ReturnEmptyCart()
    {
        await PostAsync(_products.RemoveStatusCode, quantity: 1);

        var response = await DeleteAsync(_products.RemoveStatusCode);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var cart = await GetCartAsync();

        cart.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task GetTotalCartProducts_Should_ReturnTotalQuantity()
    {
        await PostAsync(_products.MultipleQuantity, 2);
        await PostAsync(_products.AddProduct, 3);

        int total = await Client.GetAsync<int>("api/cart/totalCartProducts");

        total.Should().Be(5);
    }

    [Fact]
    public async Task UpdateProductAboveStock_Should_ReturnBadRequest()
    {
        await PostAsync(_products.OverStock, 1);

        var response = await PutAsync(_products.OverStock, 9_999_999);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("cart_stock_exceeeded");

        var cart = await GetCartAsync();

        cart.Items.Should().ContainSingle();
        cart.Items[0].Quantity.Should().Be(1);
    }

    [Fact]
    public async Task UpdateProductNotInCart_Should_ReturnBadRequest()
    {
        var response = await PutAsync(_products.AddProduct, 1);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("product_not_found");
    }

    [Fact]
    public async Task OverStock_Should_ReturnBadRequest()
    {
        var response = await Client.SendJsonAsync(
            HttpMethod.Post,
            "api/cart",
            new AddCartItemCommand(_products.OverStock, 9_999_999));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("cart_stock_exceeeded");
    }

    [Fact]
    public async Task RemoveProductNotInCart_Should_ReturnBadRequest()
    {
        var response = await DeleteAsync(_products.AddProduct);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("product_not_found");
    }

    [Fact]
    public async Task AddMissingProduct_Should_ReturnBadRequest()
    {
        var response = await Client.SendJsonAsync(
            HttpMethod.Post,
            "api/cart",
            new AddCartItemCommand(Guid.NewGuid(), 1));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("product_not_found");
    }

    [Fact]
    public async Task AddProductWithNonPositiveQuantity_Should_ReturnBadRequest()
    {
        var response = await Client.SendJsonAsync(
            HttpMethod.Post,
            "api/cart",
            new AddCartItemCommand(_products.AddProduct, 0));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("cart_stock_is_incorrect");
    }

    [Fact]
    public async Task UpdateProductWithMismatchedRouteId_Should_ReturnBadRequest()
    {
        await PostAsync(_products.UpdateProduct, 1);

        var response = await Client.SendJsonAsync(
            HttpMethod.Put,
            $"api/cart/{_products.AddProduct}",
            new ChangeCartItemCommand(Guid.NewGuid(), 2));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private async Task<CartDto> GetCartAsync()
    {
        return await Client.GetAsync<CartDto>("api/cart");
    }

    private async Task<HttpResponseMessage> PutAsync(Guid productId, int quantity)
    {
        return await Client.SendJsonAsync(
            HttpMethod.Put,
            $"api/cart/{productId}",
            new ChangeCartItemCommand(productId, quantity));
    }

    private async Task<HttpResponseMessage> PostAsync(Guid productId, int quantity)
    {
        return await Client.PostAsync(
            "api/cart",
            new AddCartItemCommand(productId, quantity));
    }

    private async Task<HttpResponseMessage> DeleteAsync(Guid productId)
    {
        return await Client.DeleteAsync($"api/cart/{productId}");
    }

    private sealed record TestProducts(
        Guid AddProduct,
        Guid RemoveProduct,
        Guid MultipleQuantity,
        Guid DeleteAll,
        Guid DifferentQuantities,
        Guid UpdateProduct,
        Guid RemoveStatusCode,
        Guid OverStock);
}
