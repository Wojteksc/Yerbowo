namespace Yerbowo.Unit.Tests.Application.Products.Command;

public class RemoveProductHandlerTest
{
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly RemoveProductHandler _handler;
    private readonly Guid _productId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private readonly Guid _subcategoryId = Guid.Parse("10000000-0000-0000-0000-000000000001");

    public RemoveProductHandlerTest()
    {
        _productRepositoryMock = new Mock<IProductRepository>();
        _localizer = StringLocalizerFactory.Create();
        _handler = new RemoveProductHandler(_productRepositoryMock.Object, _localizer);
    }

    [Fact]
    public async Task Given_ExistingProduct_When_HandlerExecuted_Then_RemovesProduct()
    {
        var product = ProductMother.Valid(id: _productId);
        var request = RemoveProductCommandMother.Valid(id: _productId);

        SetupProductFound(product);

        await _handler.Handle(request, CancellationToken.None);

        VerifyProductRemoved(product);
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_NonExistingProduct_When_HandlerExecuted_Then_ThrowsProductNotFoundException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.ProductNotFound);
        var handler = new RemoveProductHandler(_productRepositoryMock.Object, localizer);

        var request = RemoveProductCommandMother.Valid(id: Guid.NewGuid());

        SetupProductNotFound(request.Id);

        var act = async () => await handler.Handle(request, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<ProductNotFoundException>(because: "non-existing product should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyProductNotRemoved();
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_AlreadyRemovedProduct_When_HandlerExecuted_Then_ThrowsProductNotFoundException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.ProductNotFound);
        var handler = new RemoveProductHandler(_productRepositoryMock.Object, localizer);

        var product = ProductMother.Removed(id: _productId);
        var request = RemoveProductCommandMother.Valid(id: _productId);

        SetupProductFound(product);

        var act = async () => await handler.Handle(request, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<ProductNotFoundException>(because: "already removed product should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyProductNotRemoved();
    }

    private void SetupProductFound(Product product) =>
        _productRepositoryMock.Setup(x => x.GetAsync(_productId)).ReturnsAsync(product);

    private void SetupProductNotFound(Guid id) =>
        _productRepositoryMock.Setup(x => x.GetAsync(id)).ReturnsAsync((Product?)null);

    private void VerifyProductRemoved(Product product) =>
        _productRepositoryMock.Verify(x => x.RemoveAsync(product), Times.Once);

    private void VerifyProductNotRemoved() =>
        _productRepositoryMock.Verify(x => x.RemoveAsync(It.IsAny<Product>()), Times.Never);
}