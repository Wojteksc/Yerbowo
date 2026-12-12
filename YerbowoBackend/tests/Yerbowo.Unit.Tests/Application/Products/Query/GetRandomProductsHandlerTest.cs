namespace Yerbowo.Unit.Tests.Application.Products.Query;

public class GetRandomProductsHandlerTest
{
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly GetRandomProductsHandler _handler;

    public GetRandomProductsHandlerTest()
    {
        _productRepositoryMock = new Mock<IProductRepository>();
        _handler = new GetRandomProductsHandler(_productRepositoryMock.Object);
    }

    [Fact]
    public async Task Given_ProductsWithAllStates_When_GetRandom_Then_ReturnsGroupedProducts()
    {
        var categoryEntity = new Category(Guid.NewGuid(), "Test Category", "Description", "category-image.png");
        var subcategoryEntity = new Subcategory(Guid.NewGuid(), categoryEntity.Id, "Test Subcategory", "Description", "sub-image.png");
        ProductMother.AttachCategory(subcategoryEntity, categoryEntity);

        var products = new List<Product>();

        for (int i = 1; i <= 10; i++)
        {
            var product = ProductMother.Valid(
                id: Guid.NewGuid(),
                subcategoryId: subcategoryEntity.Id,
                name: $"Bestseller {i}",
                price: 10m + i,
                state: ProductState.Bestseller);
            products.Add(product);
        }

        for (int i = 1; i <= 10; i++)
        {
            var product = ProductMother.Valid(
                id: Guid.NewGuid(),
                subcategoryId: subcategoryEntity.Id,
                name: $"New Product {i}",
                price: 20m + i,
                state: ProductState.New);
            products.Add(product);
        }

        for (int i = 1; i <= 10; i++)
        {
            var product = ProductMother.Valid(
                id: Guid.NewGuid(),
                subcategoryId: subcategoryEntity.Id,
                name: $"Promotion {i}",
                price: 15m + i,
                oldPrice: 25m + i,
                state: ProductState.Promotion);
            products.Add(product);
        }

        SetupBrowseRandomAsync(products);

        var request = new GetRandomProductsQuery();
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().NotBeNull();
        result.Bestsellers.Should().HaveCountLessOrEqualTo(4, because: "max 4 bestsellers");
        result.Bestsellers.Should().OnlyContain(p => p.State == ProductState.Bestseller, because: "bestsellers should only contain bestseller products");
        
        result.News.Should().HaveCountLessOrEqualTo(4, because: "max 4 news");
        result.News.Should().OnlyContain(p => p.State == ProductState.New, because: "news should only contain new products");
        
        result.Promotions.Should().HaveCountLessOrEqualTo(4, because: "max 4 promotions");
        result.Promotions.Should().OnlyContain(p => p.Price != p.OldPrice, because: "promotions should only contain products with price different from old price");

        VerifyBrowseRandomCalled();
    }

    [Fact]
    public async Task Given_NoProducts_When_GetRandom_Then_ReturnsEmptyCollections()
    {
        var products = new List<Product>();

        SetupBrowseRandomAsync(products);

        var request = new GetRandomProductsQuery();
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().NotBeNull();
        result.Bestsellers.Should().BeEmpty();
        result.News.Should().BeEmpty();
        result.Promotions.Should().BeEmpty();

        VerifyBrowseRandomCalled();
    }

    [Fact]
    public async Task Given_OnlyBestsellersWithPriceDifferentFromOldPrice_When_GetRandom_Then_ReturnsBestsellersAndPromotions()
    {
        var products = new List<Product>();

        for (int i = 1; i <= 10; i++)
        {
            var product = ProductMother.Valid(
                id: Guid.NewGuid(),
                name: $"Bestseller {i}",
                price: 10m + i,
                oldPrice: 0m,
                state: ProductState.Bestseller);
            
            product.State.Should().Be(ProductState.Bestseller, because: "product should be created as Bestseller");
            products.Add(product);
        }

        SetupBrowseRandomAsync(products);

        var request = new GetRandomProductsQuery();
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().NotBeNull();
        result.Bestsellers.Should().HaveCountLessOrEqualTo(4, because: "max 4 bestsellers");
        result.Bestsellers.Should().OnlyContain(p => p.State == ProductState.Bestseller);
        
        result.News.Should().BeEmpty(because: "no new products exist");
        
        result.Promotions.Should().HaveCountLessOrEqualTo(4, because: "max 4 promotions");
        result.Promotions.Should().OnlyContain(p => p.Price != p.OldPrice, because: "promotions are defined by price difference");

        VerifyBrowseRandomCalled();
    }

    [Fact]
    public async Task Given_OnlyBestsellersWithSamePriceAndOldPrice_When_GetRandom_Then_ReturnsOnlyBestsellers()
    {
        var products = new List<Product>();

        for (int i = 1; i <= 10; i++)
        {
            var product = ProductMother.Valid(
                id: Guid.NewGuid(),
                name: $"Bestseller {i}",
                price: 10m + i,
                oldPrice: 10m + i,
                state: ProductState.Bestseller);
            products.Add(product);
        }

        SetupBrowseRandomAsync(products);

        var request = new GetRandomProductsQuery();
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().NotBeNull();
        result.Bestsellers.Should().HaveCountLessOrEqualTo(4);
        result.Bestsellers.Should().OnlyContain(p => p.State == ProductState.Bestseller);
        
        result.News.Should().BeEmpty();
        result.Promotions.Should().BeEmpty(because: "products with same price and oldPrice are not promotions");

        VerifyBrowseRandomCalled();
    }

    [Fact]
    public async Task Given_OnlyNewProducts_When_GetRandom_Then_ReturnsNewsAndPromotions()
    {
        var products = new List<Product>();

        for (int i = 1; i <= 10; i++)
        {
            var product = ProductMother.Valid(
                id: Guid.NewGuid(),
                name: $"New Product {i}",
                price: 20m + i,
                state: ProductState.New);
            products.Add(product);
        }

        SetupBrowseRandomAsync(products);

        var request = new GetRandomProductsQuery();
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().NotBeNull();
        result.Bestsellers.Should().BeEmpty();
        result.News.Should().HaveCountLessOrEqualTo(4);
        result.News.Should().OnlyContain(p => p.State == ProductState.New);
        result.Promotions.Should().HaveCountLessOrEqualTo(4);
        result.Promotions.Should().OnlyContain(p => p.Price != p.OldPrice);

        VerifyBrowseRandomCalled();
    }

    [Fact]
    public async Task Given_OnlyPromotionProducts_When_GetRandom_Then_ReturnsOnlyPromotions()
    {
        var products = new List<Product>();

        for (int i = 1; i <= 10; i++)
        {
            var product = ProductMother.Valid(
                id: Guid.NewGuid(),
                name: $"Promotion {i}",
                price: 15m + i,
                oldPrice: 25m + i,
                state: ProductState.Promotion);
            products.Add(product);
        }

        SetupBrowseRandomAsync(products);

        var request = new GetRandomProductsQuery();
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().NotBeNull();
        result.Bestsellers.Should().BeEmpty();
        result.News.Should().BeEmpty();
        result.Promotions.Should().HaveCountLessOrEqualTo(4);
        result.Promotions.Should().OnlyContain(p => p.Price != p.OldPrice);

        VerifyBrowseRandomCalled();
    }

    private void SetupBrowseRandomAsync(List<Product> products) =>
        _productRepositoryMock
            .Setup(x => x.BrowseRandomAsync(30))
            .ReturnsAsync(products);

    private void VerifyBrowseRandomCalled() =>
        _productRepositoryMock.Verify(x => x.BrowseRandomAsync(30), Times.Once);
}