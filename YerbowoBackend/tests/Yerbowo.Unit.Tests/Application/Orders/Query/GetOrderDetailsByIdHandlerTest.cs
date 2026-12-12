namespace Yerbowo.Unit.Tests.Application.Orders.Query;

public class GetOrderDetailsByIdHandlerTest
{
    private readonly Mock<IOrderRepository> _orderRepositoryMock;
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly GetOrderDetailsByIdHandler _handler;

    public GetOrderDetailsByIdHandlerTest()
    {
        _orderRepositoryMock = new Mock<IOrderRepository>();
        _productRepositoryMock = new Mock<IProductRepository>();
        _handler = new GetOrderDetailsByIdHandler(_orderRepositoryMock.Object, _productRepositoryMock.Object);
    }

    [Fact]
    public async Task Given_ExistingOrder_When_GetDetails_Then_ReturnsOrderDetailsDto()
    {
        var orderId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        var productId1 = Guid.NewGuid();
        var productId2 = Guid.NewGuid();
        var orderItemId1 = Guid.NewGuid();
        var orderItemId2 = Guid.NewGuid();

        var orderItems = OrderItemMother.CreateMultiple(
            (productId1, 4, 36.45m),
            (productId2, 1, 45m));

        var order = OrderMother.WithItems(orderItems, orderId, userId, addressId, OrderStatus.Completed);

        var product1 = OrderProductMother.Valid(productId1, "Product 1", "image1.png");
        var product2 = OrderProductMother.Valid(productId2, "Product 2", "image2.png");

        SetupGetOrder(orderId, order);
        SetupGetProducts(product1, product2);

        var request = new GetOrderDetailsByIdQuery(orderId, userId);
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().NotBeNull();
        result!.Id.Should().Be(orderId);
        result.TotalCost.Should().Be(36.45m * 4 + 45m);
        result.OrderItems.Should().HaveCount(2);

        var item1 = result.OrderItems[0];
        item1.Quantity.Should().Be(4);
        item1.Price.Should().Be(36.45m);
        item1.Sum.Should().Be(145.80m);
        item1.ProductName.Should().Be("Product 1");
        item1.ProductImage.Should().Be("image1.png");

        var item2 = result.OrderItems[1];
        item2.Quantity.Should().Be(1);
        item2.Price.Should().Be(45m);
        item2.Sum.Should().Be(45m);
        item2.ProductName.Should().Be("Product 2");
        item2.ProductImage.Should().Be("image2.png");
    }

    [Fact]
    public async Task Given_NonExistingOrder_When_GetDetails_Then_ReturnsNull()
    {
        var orderId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        SetupGetOrder(orderId, null);

        var request = new GetOrderDetailsByIdQuery(orderId, userId);
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().BeNull();
    }

    [Fact]
    public async Task Given_OrderOwnedByAnotherUser_When_GetDetails_Then_ReturnsNull()
    {
        var orderId = Guid.NewGuid();
        var orderOwnerId = Guid.NewGuid();
        var requestingUserId = Guid.NewGuid();
        var order = OrderMother.WithItems(
            OrderItemMother.CreateMultiple((Guid.NewGuid(), 1, 10m)),
            orderId,
            orderOwnerId,
            Guid.NewGuid(),
            OrderStatus.New);

        SetupGetOrder(orderId, order);

        var request = new GetOrderDetailsByIdQuery(orderId, requestingUserId);
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().BeNull(because: "order owned by another user must not be exposed");
    }

    private void SetupGetOrder(Guid orderId, Order? order) =>
        _orderRepositoryMock.Setup(x => x.GetAsync(orderId)).ReturnsAsync(order);

    private void SetupGetProducts(params Product[] products) =>
        _productRepositoryMock
            .Setup(x => x.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>()))
            .ReturnsAsync(products.ToList());
}