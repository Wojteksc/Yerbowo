namespace Yerbowo.Unit.Tests.Application.Mappers;

public class CartMappersTest
{
    private readonly Category _category;
    private readonly Subcategory _subcategory;
    private readonly Product _product;
    private readonly CartItemDto _cartItemDto;

    public CartMappersTest()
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

        _cartItemDto = new CartItemDto
        {
            Product = _product.ToCartItemDto(),
            Quantity = 2
        };
    }

    [Fact]
    public void Given_CartItemsWithProducts_When_ToDto_Then_ReturnsCartDto()
    {
        var items = new List<CartItemDto> { _cartItemDto };
        var productDict = new Dictionary<Guid, Product> { [_product.Id] = _product };

        var dto = items.ToDto(productDict);

        dto.Should().NotBeNull();
        dto.Items.Should().HaveCount(1);
        dto.Items[0].Product.Should().NotBeNull();
        dto.Items[0].Product!.Name.Should().Be(_product.Name);
        dto.Items[0].Quantity.Should().Be(2);
        dto.Sum.Should().Be(_product.Price.Value * 2);
        dto.TotalItems.Should().Be(2);
    }

    [Fact]
    public void Given_CartItemsWithProductNotInDictionary_When_ToDto_Then_ReturnsCartDtoWithNullProduct()
    {
        var otherProduct = ProductMother.Valid(
            id: Guid.NewGuid(),
            name: "Other Product",
            price: 50m,
            oldPrice: 60m,
            stock: 5,
            state: ProductState.New);
        
        var cartItemWithOtherProduct = new CartItemDto
        {
            Product = otherProduct.ToCartItemDto(),
            Quantity = 2
        };
        var items = new List<CartItemDto> { cartItemWithOtherProduct };
        var productDict = new Dictionary<Guid, Product>();

        var dto = items.ToDto(productDict);

        dto.Should().NotBeNull();
        dto.Items.Should().HaveCount(1);
        dto.Items[0].Product.Should().BeNull();
        dto.Items[0].Quantity.Should().Be(2);
        dto.Sum.Should().Be(otherProduct.Price.Value * 2);
        dto.TotalItems.Should().Be(2);
    }

    [Fact]
    public void Given_EmptyCartItems_When_ToDto_Then_ReturnsEmptyCartDto()
    {
        var items = new List<CartItemDto>();
        var productDict = new Dictionary<Guid, Product>();

        var dto = items.ToDto(productDict);

        dto.Should().NotBeNull();
        dto.Items.Should().BeEmpty();
        dto.Sum.Should().Be(0);
        dto.TotalItems.Should().Be(0);
    }

    [Fact]
    public void Given_CartItemDtoWithProduct_When_ToDto_Then_ReturnsCartItemDtoWithProduct()
    {
        var productDict = new Dictionary<Guid, Product> { [_product.Id] = _product };

        var dto = _cartItemDto.ToDto(productDict.GetValueOrDefault(_product.Id));

        dto.Should().NotBeNull();
        dto.Product.Should().NotBeNull();
        dto.Product!.Name.Should().Be(_product.Name);
        dto.Quantity.Should().Be(2);
    }

    [Fact]
    public void Given_CartItemDtoWithNullProduct_When_ToDto_Then_ReturnsCartItemDtoWithNullProduct()
    {
        var dto = _cartItemDto.ToDto(null);

        dto.Should().NotBeNull();
        dto.Product.Should().BeNull();
        dto.Quantity.Should().Be(2);
    }
}