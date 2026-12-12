namespace Yerbowo.Unit.Tests.Application.Orders.Query;

public class GetOrdersByUserIdHandlerTest
{
    private readonly Mock<IOrderRepository> _orderRepositoryMock;
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly GetOrdersByUserIdHandler _handler;

    public GetOrdersByUserIdHandlerTest()
    {
        _orderRepositoryMock = new Mock<IOrderRepository>();
        _productRepositoryMock = new Mock<IProductRepository>();
        _handler = new GetOrdersByUserIdHandler(_orderRepositoryMock.Object, _productRepositoryMock.Object);
    }
    
    [Fact]
    public async Task Given_UserWithOrders_When_GetOrders_Then_ReturnsOrderDtos()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var orderItemId1 = Guid.NewGuid();
        var orderItemId2 = Guid.NewGuid();
        var productId1 = Guid.NewGuid();
        var productId2 = Guid.NewGuid();
        var addressId = Guid.NewGuid();

        var orderItems = OrderItemMother.CreateMultiple(
            (productId1, 4, 36.45m),
            (productId2, 1, 45m));

        var order = OrderMother.WithItems(orderItems, orderId, userId, addressId, OrderStatus.Completed);

        var product1 = OrderProductMother.Valid(productId1, "Product 1", "image1.png");
        var product2 = OrderProductMother.Valid(productId2, "Product 2", "image2.png");

        SetupGetOrdersByUser(userId, order);
        SetupGetProducts(product1, product2);

        var request = new GetOrdersByUserIdQuery(userId);
        var result = await _handler.Handle(request, CancellationToken.None);

        var resultList = result.ToList();
        resultList.Should().HaveCount(1);
        
        var dto = resultList[0];
        dto.Id.Should().Be(orderId);
        dto.Status.Should().Be("Skompletowane");
        dto.Total.Should().Be(36.45m * 4 + 45m);
        dto.ProductImages.Should().HaveCount(2);
        dto.ProductImages[0].Quantity.Should().Be(4);
        dto.ProductImages[1].Quantity.Should().Be(1);
    }

    [Fact]
    public async Task Given_UserWithoutOrders_When_GetOrders_Then_ReturnsEmptyList()
    {
        var userId = Guid.NewGuid();

        SetupGetOrdersByUser(userId, new List<Order>());

        var request = new GetOrdersByUserIdQuery(userId);
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().BeEmpty();
    }

    private void SetupGetOrdersByUser(Guid userId, Order order) =>
        _orderRepositoryMock.Setup(x => x.GetByUserAsync(userId)).ReturnsAsync(new List<Order> { order });

    private void SetupGetOrdersByUser(Guid userId, List<Order> orders) =>
        _orderRepositoryMock.Setup(x => x.GetByUserAsync(userId)).ReturnsAsync(orders);

    private void SetupGetProducts(params Product[] products) =>
        _productRepositoryMock
            .Setup(x => x.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>()))
            .ReturnsAsync(products.ToList());
}