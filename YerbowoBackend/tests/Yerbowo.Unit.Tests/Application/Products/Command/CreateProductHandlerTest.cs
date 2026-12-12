namespace Yerbowo.Unit.Tests.Application.Products.Command;

public class CreateProductHandlerTest
{
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly Mock<IIdGenerator> _idGeneratorMock;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly CreateProductHandler _handler;
    private readonly Guid _productId = Guid.Parse("00000000-0000-0000-0000-000000001000");
    private readonly Guid _subcategoryId = Guid.Parse("10000000-0000-0000-0000-000000001000");

    public CreateProductHandlerTest()
    {
        _productRepositoryMock = new Mock<IProductRepository>();
        _idGeneratorMock = new Mock<IIdGenerator>();
        _localizer = StringLocalizerFactory.Create();
        _handler = new CreateProductHandler(_productRepositoryMock.Object, _localizer, _idGeneratorMock.Object);
    }

    [Fact]
    public async Task Given_ValidCommand_When_HandlerExecuted_Then_CreatesProductAndReturnsId()
    {
        var command = CreateProductCommandMother.Valid(subcategoryId: _subcategoryId);
        var slug = command.Name.ToSlug();

        SetupSlugNotExists(slug);
        SetupIdGeneration(_productId);
        SetupProductCreation();

        var resultId = await _handler.Handle(command, CancellationToken.None);

        resultId.Should().Be(_productId, because: "handler should return generated product ID");
        VerifyProductCreated(product =>
        {
            product.SubcategoryId.Should().Be(_subcategoryId, because: "subcategory ID should match command");
            product.Code.Should().Be(command.Code, because: "code should match command");
            product.Name.Should().Be(command.Name, because: "name should match command");
            product.Description.Should().Be(command.Description, because: "description should match command");
            product.Price.Value.Should().Be(command.Price, because: "price should match command");
            product.OldPrice.Should().Be(Money.Zero, because: "old price should be zero for new product");
            product.Stock.Should().Be(command.Stock, because: "stock should match command");
            product.State.Should().Be(command.State, because: "state should match command");
            product.Image.Should().Be(command.Image, because: "image should match command");
            product.Slug.Should().Be(command.Name.ToSlug(), because: "slug should be generated from name");
        });
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_ExistingProductName_When_HandlerExecuted_Then_ThrowsProductNameIsAlreadyExistsException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.ProductNameIsAlreadyExists);
        var handler = new CreateProductHandler(_productRepositoryMock.Object, localizer, _idGeneratorMock.Object);

        var command = CreateProductCommandMother.Valid();

        SetupSlugExists(command.Name.ToSlug());
        SetupIdGeneration(Guid.NewGuid());

        var act = async () => await handler.Handle(command, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<ProductNameIsAlreadyExistsException>(because: "existing product name should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyProductNotCreated();
    }

    [Theory]
    [MemberData(nameof(ValidatedProductFieldCase.CreateFields), MemberType = typeof(ValidatedProductFieldCase))]
    public async Task Given_InvalidField_When_HandlerExecuted_Then_ThrowsArgumentException(ValidatedProductFieldCase testCase)
    {
        var command = CreateProductCommandMother.WithInvalidValue(testCase.FieldName, testCase.InvalidValue);

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>(because: $"{testCase.FieldName} with {testCase.Description} should be rejected");
    }

    private void SetupSlugNotExists(string slug) =>
        _productRepositoryMock.Setup(x => x.ExistsAsync(slug)).ReturnsAsync(false);

    private void SetupSlugExists(string slug) =>
        _productRepositoryMock.Setup(x => x.ExistsAsync(slug)).ReturnsAsync(true);

    private void SetupIdGeneration(Guid id) =>
        _idGeneratorMock.Setup(x => x.Generate()).Returns(id);

    private void SetupProductCreation() =>
        _productRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);

    private void VerifyProductCreated(Action<Product>? assertions = null)
    {
        Product? capturedProduct = null;
        _productRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Product>()))
            .Callback<Product>(p => capturedProduct = p)
            .Returns(Task.CompletedTask);
        
        _productRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Product>()), Times.Once);
        
        if (assertions != null && capturedProduct != null)
        {
            assertions(capturedProduct);
        }
    }

    private void VerifyProductNotCreated() =>
        _productRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Product>()), Times.Never);
}