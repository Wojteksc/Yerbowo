namespace Yerbowo.Unit.Tests.Application.Products.Query;

public class GetProductBySlugHandlerTest
{
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly GetProductBySlugHandler _handler;

    public GetProductBySlugHandlerTest()
    {
        _productRepositoryMock = new Mock<IProductRepository>();
        _localizer = StringLocalizerFactory.Create();
        _handler = new GetProductBySlugHandler(_productRepositoryMock.Object, _localizer);
    }

    [Fact]
    public async Task Given_ExistingProductSlug_When_GetDetails_Then_ReturnsProductDetailsDto()
    {
        var slug = "test-product";
        var product = ProductMother.Valid(
            name: "Test Product",
            price: 100m,
            oldPrice: 120m,
            stock: 10,
            state: ProductState.Bestseller);

        SetupGetProduct(slug, product);

        var request = new GetProductBySlugQuery(slug);
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().NotBeNull();
        result!.Id.Should().Be(product.Id);
        result.Name.Should().Be(product.Name);
        result.Code.Should().Be(product.Code);
        result.Description.Should().Be(product.Description);
        result.Price.Should().Be(product.Price.Value);
        result.OldPrice.Should().Be(product.OldPrice.Value);
        result.Stock.Should().Be(product.Stock);
        result.State.Should().Be(product.State);
        result.Image.Should().Be(product.Image);
        result.Category.Should().Be(product.Subcategory!.Category!.Name);
        result.Subcategory.Should().Be(product.Subcategory!.Name);

        VerifyGetProductCalledOnce(slug);
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_NonExistingProductSlug_When_GetDetails_Then_ThrowsProductNotFoundException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.ProductNotFound);
        var handler = new GetProductBySlugHandler(_productRepositoryMock.Object, localizer);

        var slug = "non-existing-product";
        var request = new GetProductBySlugQuery(slug);

        SetupGetProductNotFound(slug);

        var act = async () => await handler.Handle(request, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<ProductNotFoundException>(because: "non-existing product should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
    }

    private void SetupGetProduct(string slug, Product product) =>
        _productRepositoryMock.Setup(x => x.GetWithCategoryAsync(slug)).ReturnsAsync(product);

    private void SetupGetProductNotFound(string slug) =>
        _productRepositoryMock.Setup(x => x.GetWithCategoryAsync(slug)).ReturnsAsync((Product?)null);

    private void VerifyGetProductCalledOnce(string slug) =>
        _productRepositoryMock.Verify(x => x.GetWithCategoryAsync(slug), Times.Once);
}