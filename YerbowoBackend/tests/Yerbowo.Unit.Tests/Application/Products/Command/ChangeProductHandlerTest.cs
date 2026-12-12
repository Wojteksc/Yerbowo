namespace Yerbowo.Unit.Tests.Application.Products.Command;

public class ChangeProductHandlerTest
{
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly ChangeProductHandler _handler;
    private readonly Guid _productId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private readonly Guid _subcategoryId = Guid.Parse("10000000-0000-0000-0000-000000000001");

    public ChangeProductHandlerTest()
    {
        _productRepositoryMock = new Mock<IProductRepository>();
        _localizer = StringLocalizerFactory.Create();
        _handler = new ChangeProductHandler(_productRepositoryMock.Object, _localizer);
    }

    [Fact]
    public async Task Given_ExistingProduct_When_ValidCommand_Then_UpdatesProduct()
    {
        var originalPrice = 34m;
        var newPrice = 20m;
        var productDb = ProductMother.Valid(id: _productId, subcategoryId: _subcategoryId, price: originalPrice);
        var request = ChangeProductCommandMother.Valid(id: _productId, subcategoryId: _subcategoryId, price: newPrice);
        var slug = request.Name.ToSlug();

        SetupProductFound(productDb);
        SetupSlugNotExists(slug);
        SetupProductUpdate(productDb);

        await _handler.Handle(request, CancellationToken.None);

        VerifyProductUpdated(productDb);
        productDb.Name.Should().Be(request.Name, because: "name should be updated");
        productDb.Code.Should().Be(request.Code, because: "code should be updated");
        productDb.Description.Should().Be(request.Description, because: "description should be updated");
        productDb.Price.Value.Should().Be(request.Price, because: "price should be updated");
        productDb.Stock.Should().Be(request.Stock, because: "stock should be updated");
        productDb.State.Should().Be(request.State, because: "state should be updated");
        productDb.Image.Should().Be(request.Image, because: "image should be updated");
        productDb.Slug.Should().Be(request.Name.ToSlug(), because: "slug should be updated");
        productDb.OldPrice.Value.Should().Be(originalPrice, because: "old price should be set to previous price");
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_NonExistingProduct_When_HandlerExecuted_Then_ThrowsProductNotFoundException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.ProductNotFound);
        var handler = new ChangeProductHandler(_productRepositoryMock.Object, localizer);

        var request = ChangeProductCommandMother.Valid(id: _productId, name: "NonExistingProduct");

        SetupProductNotFound(request.Id);

        var act = async () => await handler.Handle(request, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<ProductNotFoundException>(because: "non-existing product should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyProductNotUpdated();
    }

    

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_PromotionProductWithHigherPrice_When_HandlerExecuted_Then_ThrowsPromotionalProductPriceMustBeLowerException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.PromotionalProductPriceMustBeLowerThanCurrent);
        var handler = new ChangeProductHandler(_productRepositoryMock.Object, localizer);

        var productDb = ProductMother.WithPromotionPrice(price: 20m, oldPrice: 34m, id: _productId);
        var request = ChangeProductCommandMother.WithPromotionPrice(price: 10000m, id: _productId);

        SetupProductFound(productDb);
        SetupSlugNotExists(request.Name.ToSlug());

        var act = async () => await handler.Handle(request, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<PromotionalProductPriceMustBeLowerException>(because: "promotion price higher than current should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyProductNotUpdated();
    }

    [Theory]
    [MemberData(nameof(ValidatedProductFieldCase.ChangeFields), MemberType = typeof(ValidatedProductFieldCase))]
    public async Task Given_ExistingProduct_When_InvalidField_Then_ThrowsArgumentException(ValidatedProductFieldCase testCase)
    {
        var productDb = ProductMother.Valid(id: _productId);
        var request = ChangeProductCommandMother.WithInvalidValue(testCase.FieldName, testCase.InvalidValue, id: _productId);

        SetupProductFound(productDb);
        SetupSlugNotExists(request.Name.ToSlug());

        var act = async () => await _handler.Handle(request, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>(because: $"{testCase.FieldName} with {testCase.Description} should be rejected");
        VerifyProductNotUpdated();
    }

    private void SetupProductFound(Product product) =>
        _productRepositoryMock.Setup(x => x.GetAsync(_productId)).ReturnsAsync(product);

    private void SetupProductNotFound(Guid id) =>
        _productRepositoryMock.Setup(x => x.GetAsync(id)).ReturnsAsync((Product?)null);

    private void SetupSlugNotExists(string slug) =>
        _productRepositoryMock.Setup(x => x.ExistsAsync(slug)).ReturnsAsync(false);

    private void SetupSlugExists(string slug) =>
        _productRepositoryMock.Setup(x => x.ExistsAsync(slug)).ReturnsAsync(true);

    private void SetupProductUpdate(Product product) =>
        _productRepositoryMock.Setup(x => x.UpdateAsync(product)).Returns(Task.CompletedTask);

    private void VerifyProductUpdated(Product product) =>
        _productRepositoryMock.Verify(x => x.UpdateAsync(product), Times.Once);

    private void VerifyProductNotUpdated() =>
        _productRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<Product>()), Times.Never);
}