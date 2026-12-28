namespace Yerbowo.Unit.Tests.Application.Products.Query;

public class GetPagedProductsHandlerTest
{
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly GetPagedProductsHandler _handler;

    public GetPagedProductsHandlerTest()
    {
        _productRepositoryMock = new Mock<IProductRepository>();
        _handler = new GetPagedProductsHandler(_productRepositoryMock.Object);
    }

    [Fact]
    public async Task Given_SearchWithoutCategory_Then_ForwardsTrimmedTerm()
    {
        using var cancellation = new CancellationTokenSource();
        _productRepositoryMock
            .Setup(x => x.BrowseAsync(1, 20, null, null, "Amanda", cancellation.Token))
            .ReturnsAsync(PagedList<Product>.Create(new List<Product>(), 0, 1, 20));

        var result = await _handler.Handle(new PageProductQuery { Search = " Amanda " }, cancellation.Token);

        result.Products.Should().BeEmpty();
        _productRepositoryMock.Verify(x => x.BrowseAsync(1, 20, null, null, "Amanda", cancellation.Token), Times.Once);
    }

    [Fact]
    public async Task Given_ValidQuery_When_ProductsExist_Then_ReturnsPagedProducts()
    {
        var category = "test-category";
        var subcategory = "test-subcategory";
        var pageNumber = 1;
        var pageSize = 20;

        var categoryEntity = new Category(Guid.NewGuid(), "Test Category", "Description", "category-image.png");
        var subcategoryEntity = new Subcategory(Guid.NewGuid(), categoryEntity.Id, "Test Subcategory", "Description", "sub-image.png");
        ProductMother.AttachCategory(subcategoryEntity, categoryEntity);

        var products = new List<Product>
        {
            ProductMother.Valid(subcategoryId: subcategoryEntity.Id, name: "Product 1", price: 10m, oldPrice: 15m, state: ProductState.None),
            ProductMother.Valid(subcategoryId: subcategoryEntity.Id, name: "Product 2", price: 20m, oldPrice: 25m, state: ProductState.Bestseller),
            ProductMother.Valid(subcategoryId: subcategoryEntity.Id, name: "Product 3", price: 30m, oldPrice: 0m, state: ProductState.New),
        };

        var pagedList = PagedList<Product>.Create(products, products.Count, pageNumber, pageSize);

        SetupBrowseAsync(category, subcategory, pagedList, pageNumber, pageSize);

        var request = new PageProductQuery { PageNumber = pageNumber, PageSize = pageSize, Category = category, Subcategory = subcategory };
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().NotBeNull();
        result.PageNumber.Should().Be(pageNumber);
        result.PageSize.Should().Be(pageSize);
        result.TotalCount.Should().Be(3);
        result.TotalPages.Should().Be(1);
        result.Products.Should().HaveCount(3);

        VerifyBrowseAsyncCalled(category, subcategory, pageNumber, pageSize);
    }

    [Fact]
    public async Task Given_ValidQuery_When_NoProductsExist_Then_ReturnsEmptyPagedList()
    {
        var category = "empty-category";
        var subcategory = "empty-subcategory";
        var pageNumber = 1;
        var pageSize = 20;

        var pagedList = PagedList<Product>.Create(new List<Product>(), 0, pageNumber, pageSize);

        SetupBrowseAsync(category, subcategory, pagedList, pageNumber, pageSize);

        var request = new PageProductQuery { PageNumber = pageNumber, PageSize = pageSize, Category = category, Subcategory = subcategory };
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().NotBeNull();
        result.PageNumber.Should().Be(pageNumber);
        result.PageSize.Should().Be(pageSize);
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
        result.Products.Should().BeEmpty();

        VerifyBrowseAsyncCalled(category, subcategory, pageNumber, pageSize);
    }

    [Fact]
    public async Task Given_ValidQueryWithMultiplePages_When_ProductsExist_Then_ReturnsCorrectPagination()
    {
        var category = "test-category";
        var subcategory = "test-subcategory";
        var pageNumber = 2;
        var pageSize = 2;
        var totalProducts = 5;

        var products = Enumerable.Range(1, totalProducts)
            .Select(i => ProductMother.Valid(
                id: Guid.NewGuid(),
                name: $"Product {i}",
                price: i * 10m,
                state: ProductState.None))
            .ToList();

        var pagedList = PagedList<Product>.Create(
            products.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList(),
            totalProducts,
            pageNumber,
            pageSize);

        SetupBrowseAsync(category, subcategory, pagedList, pageNumber, pageSize);

        var request = new PageProductQuery { PageNumber = pageNumber, PageSize = pageSize, Category = category, Subcategory = subcategory };
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().NotBeNull();
        result.PageNumber.Should().Be(pageNumber);
        result.PageSize.Should().Be(pageSize);
        result.TotalCount.Should().Be(totalProducts);
        result.TotalPages.Should().Be(3);
        result.Products.Should().HaveCount(2);

        VerifyBrowseAsyncCalled(category, subcategory, pageNumber, pageSize);
    }

    [Fact]
    public async Task Given_ValidCategoryOnlyQuery_When_ProductsExist_Then_ReturnsProductsOfCategory()
    {
        var category = "test-category";
        var pageNumber = 1;
        var pageSize = 20;

        var categoryEntity = new Category(Guid.NewGuid(), "Test Category", "Description", "category-image.png");
        var subcategoryEntity = new Subcategory(Guid.NewGuid(), categoryEntity.Id, "Test Subcategory", "Description", "sub-image.png");
        ProductMother.AttachCategory(subcategoryEntity, categoryEntity);

        var products = new List<Product>
        {
            ProductMother.Valid(subcategoryId: subcategoryEntity.Id, name: "Product 1", price: 10m, oldPrice: 15m, state: ProductState.None),
            ProductMother.Valid(subcategoryId: subcategoryEntity.Id, name: "Product 2", price: 20m, oldPrice: 25m, state: ProductState.Bestseller),
        };

        var pagedList = PagedList<Product>.Create(products, products.Count, pageNumber, pageSize);

        _productRepositoryMock
            .Setup(x => x.BrowseAsync(pageNumber, pageSize, category, null, null, CancellationToken.None))
            .ReturnsAsync(pagedList);

        var request = new PageProductQuery { PageNumber = pageNumber, PageSize = pageSize, Category = category };
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().NotBeNull();
        result.TotalCount.Should().Be(2);
        result.Products.Should().HaveCount(2);

        _productRepositoryMock.Verify(
            x => x.BrowseAsync(pageNumber, pageSize, category, null, null, CancellationToken.None),
            Times.Once);
    }

    private void SetupBrowseAsync(string category, string subcategory, PagedList<Product> pagedList, int pageNumber, int pageSize) =>
        _productRepositoryMock
            .Setup(x => x.BrowseAsync(pageNumber, pageSize, category, subcategory, null, CancellationToken.None))
            .ReturnsAsync(pagedList);

    private void VerifyBrowseAsyncCalled(string category, string subcategory, int pageNumber, int pageSize) =>
        _productRepositoryMock.Verify(x => x.BrowseAsync(pageNumber, pageSize, category, subcategory, null, CancellationToken.None), Times.Once);
}
