namespace Yerbowo.Integration.Tests.Web.Controllers;

[Collection(IntegrationTestCollection.Name)]
public class OrdersControllerTest(IntegrationTestFixture fixture) : ApiTestBase(fixture)
{
    private static readonly Guid OtherUserId = Guid.Parse("99999999-9999-9999-9999-999999999999");

    [Fact]
    public async Task GetOrders_Should_ReturnUnauthorized_When_UserIsAnonymous()
    {
        var response = await AnonymousClient.GetAsync($"/api/users/{User.Id}/orders");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetOrders_Should_ReturnUnauthorized_When_UserDoesNotMatchRouteUser()
    {
        var response = await Client.GetAsync($"/api/users/{OtherUserId}/orders");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetOrders_Should_ReturnEmptyList_ForUserWithoutOrders()
    {
        var orders = await Client.GetAsync<List<OrderDto>>($"api/users/{User.Id}/orders");

        orders.Should().BeEmpty();
    }

    [Fact]
    public async Task GetOrders_Should_ReturnUserOrders()
    {
        var scenario = await SeedOrderAsync();

        var orders = await Client.GetAsync<List<OrderDto>>($"api/users/{User.Id}/orders");

        orders.Should().ContainSingle();

        var order = orders.Single();

        order.Id.Should().Be(scenario.OrderId);
        order.Total.Should().Be(scenario.Total);
        order.Status.Should().Be("Nowe");
        order.ProductImages.Should().ContainSingle();
        order.ProductImages[0].Quantity.Should().Be(scenario.Quantity);
        order.ProductImages[0].Name.Should().Be(scenario.ProductImage);
    }

    [Fact]
    public async Task GetOrder_Should_ReturnOrderDetails()
    {
        var scenario = await SeedOrderAsync();

        var order = await Client.GetAsync<OrderDetailsDto>(
            $"api/users/{User.Id}/orders/{scenario.OrderId}");

        order.Id.Should().Be(scenario.OrderId);
        order.TotalCost.Should().Be(scenario.Total);
        order.Address.Alias.Should().Be("Order address");
        order.OrderItems.Should().ContainSingle();

        var item = order.OrderItems[0];

        item.ProductName.Should().Be(scenario.ProductName);
        item.ProductSlug.Should().Be(scenario.ProductName.ToSlug());
        item.Quantity.Should().Be(scenario.Quantity);
        item.Price.Should().Be(scenario.Price);
        item.Sum.Should().Be(scenario.Total);
    }

    [Fact]
    public async Task GetMissingOrder_Should_ReturnNotFound()
    {
        var response = await Client.GetAsync(
            $"api/users/{User.Id}/orders/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetOrder_Should_ReturnNotFound_WhenOrderBelongsToAnotherUser()
    {
        var scenario = await SeedOrderAsync();

        string otherUserEmail = $"other-order-user-{Guid.NewGuid()}@testemail.com";
        Guid otherUserId = await SeedUserAsync(otherUserEmail);

        using var otherUserClient = await CreateAuthenticatedClientAsync(
            otherUserEmail,
            UserSeeder.DefaultPassword);

        var response = await otherUserClient.GetAsync(
            $"/api/users/{otherUserId}/orders/{scenario.OrderId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private async Task<OrderScenario> SeedOrderAsync()
    {
        const int quantity = 3;
        const decimal price = 12.50m;
        const string productImage = "test-image.jpg";

        var productSeeder = new ProductSeeder(ScopeFactory);
        string productName = $"Order Product {Guid.NewGuid():N}";

        Guid productId = await productSeeder.SeedAsync(
            code: $"ORDER-{Guid.NewGuid():N}",
            name: productName,
            price: price);

        Guid addressId = await Client.PostAsync<CreateAddressCommand, Guid>(
            $"api/users/{User.Id}/addresses",
            CreateAddress());

        Guid orderId = Guid.NewGuid();

        await using var scope = ScopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<YerbowoContext>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var order = Order.Place(
            orderId,
            User.Id,
            addressId,
            [OrderItem.Create(Guid.NewGuid(), productId, quantity, new Money(price))],
            "Test order");

        await unitOfWork.ExecuteAsync(() =>
        {
            context.Orders.Add(order);
            return Task.CompletedTask;
        });

        return new OrderScenario(
            orderId,
            productName,
            productImage,
            quantity,
            price,
            quantity * price);
    }

    private CreateAddressCommand CreateAddress() => new()
    {
        RequestingUserId = User.Id,
        Alias = "Order address",
        FirstName = User.FirstName,
        LastName = User.LastName,
        Place = "Warszawa",
        PostCode = "00-001",
        Street = "Test",
        BuildingNumber = "1",
        ApartmentNumber = "",
        Phone = "000-000-000",
        Email = User.Email
    };

    private sealed record OrderScenario(
        Guid OrderId,
        string ProductName,
        string ProductImage,
        int Quantity,
        decimal Price,
        decimal Total);
}
