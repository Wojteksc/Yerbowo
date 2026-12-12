namespace Yerbowo.Unit.Tests.Application.Cart.Command;

public class AddCartItemHandlerTest
{
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly Product _productDb;
    private readonly CartProductItemDto _cartProductItem;
    private readonly Guid _productId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private readonly Guid _subcategoryId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    private readonly Guid _categoryId = Guid.Parse("20000000-0000-0000-0000-000000000001");

    public AddCartItemHandlerTest()
    {
        _productRepositoryMock = new Mock<IProductRepository>();
        _localizer = StringLocalizerFactory.Create();

        var category = new Category(_categoryId, "Test Category", "Description", "category-image.png");
        var subcategory = new Subcategory(_subcategoryId, _categoryId, "Test Subcategory", "Description", "sub-image.png");
        ProductMother.AttachCategory(subcategory, category);

        _productDb = ProductMother.Valid(id: _productId, subcategoryId: _subcategoryId, stock: 10);
        ProductMother.AttachSubcategory(_productDb, subcategory);

        _cartProductItem = _productDb.ToCartItemDto();
    }

    [Fact]
    public async Task Given_EmptyCart_When_AddProduct_Then_ProductAddedToCart()
    {
        var command = AddCartItemCommandMother.Valid(id: _productId, quantity: 2);

        SetupProductFound();
        SetupGetByIds();

        var sessionMock = SessionMockHelper.SetupSession();
        var handler = CreateHandler(sessionMock);
        var result = await handler.Handle(command, CancellationToken.None);

        AssertCartResult(result, new List<CartItemDto> { CartItemDtoMother.Valid(_cartProductItem, 2) });
        VerifySessionSaved(sessionMock, new List<CartItemDto> { CartItemDtoMother.Valid(_cartProductItem, 2) });
    }

    [Fact]
    public async Task Given_ProductAlreadyInCart_When_AddSameProduct_Then_QuantityIncreased()
    {
        var command = AddCartItemCommandMother.Valid(id: _productId, quantity: 2);
        var existingCartProducts = new List<CartItemDto>
        {
            CartItemDtoMother.Valid(_cartProductItem, 1)
        };
        var expectedCartProducts = new List<CartItemDto>
        {
            CartItemDtoMother.Valid(_cartProductItem, 3)
        };

        SetupProductFound();
        SetupGetByIds();

        var sessionMock = SessionMockHelper.SetupSession(
            SessionKeys.CartSession,
            new List<CartItemDto> { CartItemDtoMother.Valid(_cartProductItem, 1) });
        var handler = CreateHandler(sessionMock);
        var result = await handler.Handle(command, CancellationToken.None);

        AssertCartResult(result, expectedCartProducts);
        VerifySessionSaved(sessionMock, expectedCartProducts);
    }

    [Theory]
    [InlineData(0, "en-US")]
    [InlineData(-1, "pl-PL")]
    public async Task Given_ZeroOrNegativeQuantity_When_AddProduct_Then_ThrowsCartStockIsIncorrectException_WithLocalizedMessage(int quantity, string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.CartStockIsIncorrect);

        var sessionMock = SessionMockHelper.SetupSession();
        var handler = CreateHandler(sessionMock, localizer);

        var command = AddCartItemCommandMother.WithInvalidQuantity(quantity);

        var act = async () => await handler.Handle(command, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<CartStockIsIncorrectException>(because: "zero or negative quantity should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyProductNotFetched();
        VerifySessionNotSaved(sessionMock);
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_ProductDoesNotExist_When_AddProduct_Then_ThrowsProductNotFoundException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.ProductNotFound);
        var sessionMock = SessionMockHelper.SetupSession();
        var handler = CreateHandler(sessionMock, localizer);

        var command = AddCartItemCommandMother.Valid(id: _productId, quantity: 1);

        SetupProductNotFound();

        var act = async () => await handler.Handle(command, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<ProductNotFoundException>(because: "non-existing product should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyProductFetched();
        VerifySessionNotSaved(sessionMock);
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_ProductNotInCart_When_QuantityExceedsStock_Then_ThrowsCartStockExceededException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.CartStockIsExceeded);

        var sessionMock = SessionMockHelper.SetupSession();
        var handler = CreateHandler(sessionMock, localizer);

        var command = AddCartItemCommandMother.Valid(id: _productId, quantity: _productDb.Stock + 1);

        SetupProductFound();

        var act = async () => await handler.Handle(command, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<CartStockExceeededException>(because: "quantity exceeding stock should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyProductFetched();
        VerifySessionNotSaved(sessionMock);
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_ProductInCart_When_TotalQuantityExceedsStock_Then_ThrowsCartStockExceededException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.CartStockIsExceeded);

        var sessionMock = SessionMockHelper.SetupSession(
            SessionKeys.CartSession,
            new List<CartItemDto> { CartItemDtoMother.Valid(_cartProductItem, 1) });
        var handler = CreateHandler(sessionMock, localizer);

        var command = AddCartItemCommandMother.Valid(id: _productId, quantity: _productDb.Stock);

        SetupProductFound();

        var act = async () => await handler.Handle(command, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<CartStockExceeededException>(because: "total quantity exceeding stock should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyProductFetched();
        VerifySessionNotSaved(sessionMock);
    }

    private void SetupProductFound() =>
        _productRepositoryMock
            .Setup(x => x.GetWithCategoryAsync(_productId))
            .ReturnsAsync(_productDb);

    private void SetupProductNotFound() =>
        _productRepositoryMock
            .Setup(x => x.GetWithCategoryAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Product?)null);

    private void SetupGetByIds() =>
        _productRepositoryMock
            .Setup(x => x.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>()))
            .ReturnsAsync(new List<Product> { _productDb });

    private AddCartItemHandler CreateHandler(Mock<ISession> sessionMock, IStringLocalizer<SharedResource>? localizer = null) =>
        new AddCartItemHandler(
            HttpContextAccessorFactory.Create(sessionMock),
            _productRepositoryMock.Object,
            localizer ?? _localizer);

    private static void AssertCartResult(CartDto result, List<CartItemDto> expected)
    {
        result.Items.Should().BeEquivalentTo(expected, because: "cart items should match expected");
        result.TotalItems.Should().Be(expected.Sum(i => i.Quantity), because: "total items should be sum of quantities");
    }

    private void VerifyProductFetched() =>
        _productRepositoryMock.Verify(x => x.GetWithCategoryAsync(_productId), Times.Once);

    private void VerifyProductNotFetched() =>
        _productRepositoryMock.Verify(x => x.GetWithCategoryAsync(It.IsAny<Guid>()), Times.Never);

    private static void VerifySessionSaved(Mock<ISession> sessionMock, IEnumerable<CartItemDto> expectedProducts) =>
        SessionMockHelper.VerifyCartSaved(sessionMock, expectedProducts);

    private void VerifySessionNotSaved(Mock<ISession> sessionMock) =>
        sessionMock.Verify(s => s.Set(It.IsAny<string>(), It.IsAny<byte[]>()), Times.Never);
}