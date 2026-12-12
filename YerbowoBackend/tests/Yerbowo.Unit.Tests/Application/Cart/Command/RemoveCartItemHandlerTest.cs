namespace Yerbowo.Unit.Tests.Application.Cart.Command;

public class RemoveCartItemHandlerTest
{
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly Product _productDb;
    private readonly CartProductItemDto _cartProductItem;
    private readonly Guid _productId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private readonly Guid _subcategoryId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    private readonly Guid _categoryId = Guid.Parse("20000000-0000-0000-0000-000000000001");

    public RemoveCartItemHandlerTest()
    {
        _localizer = StringLocalizerFactory.Create();

        var category = new Category(_categoryId, "Test Category", "Description", "category-image.png");
        var subcategory = new Subcategory(_subcategoryId, _categoryId, "Test Subcategory", "Description", "sub-image.png");
        ProductMother.AttachCategory(subcategory, category);

        _productDb = ProductMother.Valid(id: _productId, subcategoryId: _subcategoryId, stock: 10);
        ProductMother.AttachSubcategory(_productDb, subcategory);

        _cartProductItem = _productDb.ToCartItemDto();
    }

    [Fact]
    public async Task Given_ProductInCart_When_RemoveProduct_Then_ProductRemoved()
    {
        var command = RemoveCartItemCommandMother.Valid(id: _productId);
        var existingCartProducts = new List<CartItemDto>
        {
            CartItemDtoMother.Valid(_cartProductItem, 1)
        };
        var expectedCartProducts = new List<CartItemDto>();

        var productRepositoryMock = new Mock<IProductRepository>();
        productRepositoryMock
            .Setup(x => x.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>()))
            .ReturnsAsync(new List<Product>());

        var sessionMock = SessionMockHelper.SetupSession(
            SessionKeys.CartSession,
            existingCartProducts);
        var handler = CreateHandler(productRepositoryMock, sessionMock);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Items.Should().BeEmpty(because: "cart should be empty after removal");
        VerifySessionSaved(sessionMock, expectedCartProducts);
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_ProductNotInCart_When_RemoveProduct_Then_ThrowsProductNotFoundException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.ProductNotFound);

        var command = RemoveCartItemCommandMother.WithId(Guid.NewGuid());
        var existingCartProducts = new List<CartItemDto>
        {
            CartItemDtoMother.Valid(_cartProductItem, 1)
        };

        var sessionMock = SessionMockHelper.SetupSession(
            SessionKeys.CartSession,
            existingCartProducts);
        var handler = CreateHandler(new Mock<IProductRepository>(), sessionMock, localizer);

        var act = async () => await handler.Handle(command, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<ProductNotFoundException>(because: "non-existing product should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifySessionNotSaved(sessionMock);
    }

    private RemoveCartItemHandler CreateHandler(
        Mock<IProductRepository> productRepositoryMock,
        Mock<ISession> sessionMock,
        IStringLocalizer<SharedResource>? localizer = null) =>
        new RemoveCartItemHandler(
            HttpContextAccessorFactory.Create(sessionMock),
            productRepositoryMock.Object,
            localizer ?? _localizer);

    private static void VerifySessionSaved(Mock<ISession> sessionMock, IEnumerable<CartItemDto> expectedProducts) =>
        SessionMockHelper.VerifyCartSaved(sessionMock, expectedProducts);

    private void VerifySessionNotSaved(Mock<ISession> sessionMock) =>
        sessionMock.Verify(s => s.Set(It.IsAny<string>(), It.IsAny<byte[]>()), Times.Never);
}