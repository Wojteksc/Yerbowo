namespace Yerbowo.Unit.Tests.Application.Mappers;

public class OrderMappersTest
{
    private readonly Category _category;
    private readonly Subcategory _subcategory;
    private readonly Product _product;
    private readonly OrderItem _orderItem;
    private readonly Order _order;
    private readonly Address _address;
    private readonly Guid _userId = Guid.NewGuid();

    public OrderMappersTest()
    {
        _category = new Category(Guid.NewGuid(), "Test Category", "Description", "category-image.png");
        _subcategory = new Subcategory(Guid.NewGuid(), _category.Id, "Test Subcategory", "Description", "sub-image.png");
        ProductMother.AttachCategory(_subcategory, _category);

        _product = ProductMother.Valid(
            id: Guid.NewGuid(),
            subcategoryId: _subcategory.Id,
            name: "Test Product",
            price: 100m,
            oldPrice: 120m,
            stock: 10,
            state: ProductState.Bestseller);
        ProductMother.AttachSubcategory(_product, _subcategory);

        _orderItem = OrderItem.Create(_product.Id, _product.Id, 2, new Money(100m));

        var items = new List<OrderItem> { _orderItem };
        _order = Order.Place(Guid.NewGuid(), _userId, Guid.NewGuid(), items, "Test comment");
        _order.ClearDomainEvents();

        _address = AddressMother.Valid(
            userId: _userId,
            street: "Test Street 1",
            place: "Test City",
            postCode: "00-001");
    }

    [Fact]
    public void Given_OrderWithItemsAndProducts_When_ToDto_Then_ReturnsOrderDto()
    {
        var productDict = new Dictionary<Guid, Product> { [_product.Id] = _product };

        var dto = _order.ToDto(productDict);

        dto.Should().NotBeNull();
        dto.Id.Should().Be(_order.Id);
        dto.Total.Should().Be(_order.TotalCost.Value);
        dto.Date.Should().Be(_order.CreatedAt?.ToString());
        dto.Status.Should().Be("Nowe");
        dto.ProductImages.Should().HaveCount(1);
        dto.ProductImages[0].Quantity.Should().Be(2);
        dto.ProductImages[0].Name.Should().Be(_product.Image);
    }

    [Fact]
    public void Given_OrderWithItemsButMissingProduct_When_ToDto_Then_ReturnsOrderDtoWithNullProductImage()
    {
        var productDict = new Dictionary<Guid, Product>();

        var dto = _order.ToDto(productDict);

        dto.Should().NotBeNull();
        dto.ProductImages.Should().HaveCount(1);
        dto.ProductImages[0].Quantity.Should().Be(2);
        dto.ProductImages[0].Name.Should().BeNull();
    }

    [Fact]
    public void Given_OrderWithAddress_When_ToDetailsDto_Then_ReturnsOrderDetailsDtoWithAddress()
    {
        var orderWithAddress = Order.Place(
            Guid.NewGuid(),
            _userId,
            _address.Id,
            new List<OrderItem> { _orderItem },
            "Test comment");
        orderWithAddress.ClearDomainEvents();
        typeof(Order).GetProperty(nameof(Order.Address))?.SetValue(orderWithAddress, _address);

        var productDict = new Dictionary<Guid, Product> { [_product.Id] = _product };

        var dto = orderWithAddress.ToDetailsDto(productDict);

        dto.Should().NotBeNull();
        dto.Id.Should().Be(orderWithAddress.Id);
        dto.TotalCost.Should().Be(orderWithAddress.TotalCost.Value);
        dto.Address.Should().NotBeNull();
        dto.Address!.Place.Should().Be(_address.Place);
        dto.OrderItems.Should().HaveCount(1);
        dto.OrderItems[0].ProductName.Should().Be(_product.Name);
    }

    [Fact]
    public void Given_OrderWithoutAddress_When_ToDetailsDto_Then_ReturnsOrderDetailsDtoWithNullAddress()
    {
        var productDict = new Dictionary<Guid, Product> { [_product.Id] = _product };

        var dto = _order.ToDetailsDto(productDict);

        dto.Should().NotBeNull();
        dto.Address.Should().BeNull();
    }

    [Fact]
    public void Given_OrderWithItemsButMissingProduct_When_ToDetailsDto_Then_ReturnsOrderDetailsDtoWithNullProductInfo()
    {
        var productDict = new Dictionary<Guid, Product>();

        var dto = _order.ToDetailsDto(productDict);

        dto.Should().NotBeNull();
        dto.OrderItems.Should().HaveCount(1);
        dto.OrderItems[0].ProductName.Should().BeNull();
        dto.OrderItems[0].ProductImage.Should().BeNull();
        dto.OrderItems[0].ProductCategorySlug.Should().BeNull();
        dto.OrderItems[0].ProductSubcategorySlug.Should().BeNull();
        dto.OrderItems[0].ProductSlug.Should().BeNull();
    }

    [Fact]
    public void Given_OrderItemWithProduct_When_ToItemDto_Then_ReturnsOrderItemDtoWithProductInfo()
    {
        var dto = _orderItem.ToItemDto(_product);

        dto.Should().NotBeNull();
        dto.ProductName.Should().Be(_product.Name);
        dto.ProductImage.Should().Be(_product.Image);
        dto.ProductCategorySlug.Should().Be(_product.Subcategory!.Category!.Slug);
        dto.ProductSubcategorySlug.Should().Be(_product.Subcategory!.Slug);
        dto.ProductSlug.Should().Be(_product.Slug);
        dto.Quantity.Should().Be(2);
        dto.Price.Should().Be(100m);
        dto.Sum.Should().Be(200m);
    }

    [Fact]
    public void Given_OrderItemWithNullProduct_When_ToItemDto_Then_ReturnsOrderItemDtoWithNullProductInfo()
    {
        var dto = _orderItem.ToItemDto(null);

        dto.Should().NotBeNull();
        dto.ProductName.Should().BeNull();
        dto.ProductImage.Should().BeNull();
        dto.ProductCategorySlug.Should().BeNull();
        dto.ProductSubcategorySlug.Should().BeNull();
        dto.ProductSlug.Should().BeNull();
    }

    [Fact]
    public void Given_OrderItemWithProductWithNoSubcategory_When_ToItemDto_Then_ReturnsNullCategoryAndSubcategorySlugs()
    {
        var productWithoutSubcategory = new Product(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Code",
            "Test Product",
            "Description",
            100m,
            120m,
            10,
            ProductState.Bestseller,
            "image.png");

        var dto = _orderItem.ToItemDto(productWithoutSubcategory);

        dto.Should().NotBeNull();
        dto.ProductCategorySlug.Should().BeNull();
        dto.ProductSubcategorySlug.Should().BeNull();
        dto.ProductSlug.Should().Be(productWithoutSubcategory.Slug);
    }

    [Fact]
    public void Given_OrderItemWithProductWithSubcategoryButNoCategory_When_ToItemDto_Then_ReturnsNullCategorySlug()
    {
        var subcategory = new Subcategory(Guid.NewGuid(), Guid.NewGuid(), "Test Subcategory", "Description", "sub-image.png");
        var product = new Product(
            Guid.NewGuid(),
            subcategory.Id,
            "Code",
            "Test Product",
            "Description",
            100m,
            120m,
            10,
            ProductState.Bestseller,
            "image.png");
        ProductMother.AttachSubcategory(product, subcategory);

        var dto = _orderItem.ToItemDto(product);

        dto.Should().NotBeNull();
        dto.ProductCategorySlug.Should().BeNull();
        dto.ProductSubcategorySlug.Should().Be(subcategory.Slug);
    }

    [Fact]
    public void Given_OrderItemWithProduct_When_ToProductImageDto_Then_ReturnsOrderProductImageDto()
    {
        var dto = _orderItem.ToProductImageDto(_product);

        dto.Should().NotBeNull();
        dto.Quantity.Should().Be(2);
        dto.Name.Should().Be(_product.Image);
    }

    [Fact]
    public void Given_OrderItemWithNullProduct_When_ToProductImageDto_Then_ReturnsOrderProductImageDtoWithNullName()
    {
        var dto = _orderItem.ToProductImageDto(null);

        dto.Should().NotBeNull();
        dto.Quantity.Should().Be(2);
        dto.Name.Should().BeNull();
    }
}