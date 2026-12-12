namespace Yerbowo.Unit.Tests.Application.Mappers;

public class ProductMappersTest
{
    private readonly Category _category;
    private readonly Subcategory _subcategory;
    private readonly Product _product;

    public ProductMappersTest()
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
    }

    [Fact]
    public void Given_Product_When_ToCardDto_Then_ReturnsProductCardDto()
    {
        var dto = _product.ToCardDto();

        dto.Should().NotBeNull();
        dto.Id.Should().Be(_product.Id);
        dto.Name.Should().Be(_product.Name);
        dto.Slug.Should().Be(_product.Slug);
        dto.CategorySlug.Should().Be(_product.Subcategory!.Category!.Slug);
        dto.SubcategorySlug.Should().Be(_product.Subcategory!.Slug);
        dto.Price.Should().Be(_product.Price.Value);
        dto.OldPrice.Should().Be(_product.OldPrice.Value);
        dto.State.Should().Be(_product.State);
        dto.Image.Should().Be(_product.Image);
        dto.CreatedAt.Should().Be(_product.CreatedAt ?? default);
    }

    [Fact]
    public void Given_Product_When_ToDto_Then_ReturnsProductDto()
    {
        var dto = _product.ToDto();

        dto.Should().NotBeNull();
        dto.Id.Should().Be(_product.Id);
        dto.Code.Should().Be(_product.Code);
        dto.Name.Should().Be(_product.Name);
        dto.Description.Should().Be(_product.Description);
        dto.Slug.Should().Be(_product.Slug);
        dto.Price.Should().Be(_product.Price.Value);
        dto.Stock.Should().Be(_product.Stock);
        dto.State.Should().Be(_product.State);
        dto.Image.Should().Be(_product.Image);
        dto.CreatedAt.Should().Be(_product.CreatedAt ?? default);
    }

    [Fact]
    public void Given_Product_When_ToDetailsDto_Then_ReturnsProductDetailsDto()
    {
        var dto = _product.ToDetailsDto();

        dto.Should().NotBeNull();
        dto.Id.Should().Be(_product.Id);
        dto.Code.Should().Be(_product.Code);
        dto.Name.Should().Be(_product.Name);
        dto.Description.Should().Be(_product.Description);
        dto.Price.Should().Be(_product.Price.Value);
        dto.OldPrice.Should().Be(_product.OldPrice.Value);
        dto.Stock.Should().Be(_product.Stock);
        dto.State.Should().Be(_product.State);
        dto.Image.Should().Be(_product.Image);
        dto.Category.Should().Be(_product.Subcategory!.Category!.Name);
        dto.Subcategory.Should().Be(_product.Subcategory!.Name);
    }

    [Fact]
    public void Given_Product_When_ToCartItemDto_Then_ReturnsCartProductItemDto()
    {
        var dto = _product.ToCartItemDto();

        dto.Should().NotBeNull();
        dto.Id.Should().Be(_product.Id);
        dto.Code.Should().Be(_product.Code);
        dto.Name.Should().Be(_product.Name);
        dto.Description.Should().Be(_product.Description);
        dto.Price.Should().Be(_product.Price.Value);
        dto.OldPrice.Should().Be(_product.OldPrice.Value);
        dto.Stock.Should().Be(_product.Stock);
        dto.State.Should().Be(_product.State);
        dto.Image.Should().Be(_product.Image);
        dto.CategorySlug.Should().Be(_product.Subcategory!.Category!.Slug);
        dto.SubcategorySlug.Should().Be(_product.Subcategory!.Slug);
        dto.Slug.Should().Be(_product.Slug);
    }

    [Fact]
    public void Given_PagedList_When_ToPagedDto_Then_ReturnsPagedProductCardDto()
    {
        var products = new List<Product> { _product };
        var pagedList = PagedList<Product>.Create(products, 1, 1, 20);

        var dto = pagedList.ToPagedDto();

        dto.Should().NotBeNull();
        dto.PageNumber.Should().Be(1);
        dto.PageSize.Should().Be(20);
        dto.TotalPages.Should().Be(1);
        dto.TotalCount.Should().Be(1);
        dto.Products.Should().HaveCount(1);
        dto.Products[0].Id.Should().Be(_product.Id);
    }

    [Fact]
    public void Given_ProductsWithStates_When_ToRandomDto_Then_ReturnsGroupedProducts()
    {
        var bestsellers = new List<Product>
        {
            ProductMother.Valid(state: ProductState.Bestseller, price: 10m, oldPrice: 0m),
            ProductMother.Valid(state: ProductState.Bestseller, price: 10m, oldPrice: 0m)
        };

        var news = new List<Product>
        {
            ProductMother.Valid(state: ProductState.New, price: 10m, oldPrice: 0m),
            ProductMother.Valid(state: ProductState.New, price: 10m, oldPrice: 0m)
        };

        var promotions = new List<Product>
        {
            ProductMother.Valid(state: ProductState.Promotion, price: 10m, oldPrice: 20m),
            ProductMother.Valid(state: ProductState.Promotion, price: 10m, oldPrice: 20m)
        };

        var dto = ProductMappers.ToRandomDto(bestsellers, news, promotions);

        dto.Should().NotBeNull();
        dto.Bestsellers.Should().HaveCount(2);
        dto.News.Should().HaveCount(2);
        dto.Promotions.Should().HaveCount(2);

        dto.Bestsellers.Should().OnlyContain(p => p.State == ProductState.Bestseller);
        dto.News.Should().OnlyContain(p => p.State == ProductState.New);
        dto.Promotions.Should().OnlyContain(p => p.Price != p.OldPrice);
    }

    [Fact]
    public void Given_EmptyLists_When_ToRandomDto_Then_ReturnsEmptyCollections()
    {
        var dto = ProductMappers.ToRandomDto(
            new List<Product>(),
            new List<Product>(),
            new List<Product>());

        dto.Should().NotBeNull();
        dto.Bestsellers.Should().BeEmpty();
        dto.News.Should().BeEmpty();
        dto.Promotions.Should().BeEmpty();
    }

    [Fact]
    public void Given_ProductWithoutSubcategory_When_ToCardDto_Then_ReturnsDtoWithNullSlugs()
    {
        var product = new Product(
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

        var dto = product.ToCardDto();

        dto.Should().NotBeNull();
        dto.CategorySlug.Should().BeNull();
        dto.SubcategorySlug.Should().BeNull();
    }

    [Fact]
    public void Given_ProductWithSubcategoryButNoCategory_When_ToCardDto_Then_ReturnsDtoWithNullCategorySlug()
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

        var dto = product.ToCardDto();

        dto.Should().NotBeNull();
        dto.CategorySlug.Should().BeNull();
        dto.SubcategorySlug.Should().Be(subcategory.Slug);
    }

    

    [Fact]
    public void Given_ProductWithoutSubcategory_When_ToDetailsDto_Then_ReturnsDtoWithNullCategoryAndSubcategory()
    {
        var product = new Product(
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

        var dto = product.ToDetailsDto();

        dto.Should().NotBeNull();
        dto.Category.Should().BeNull();
        dto.Subcategory.Should().BeNull();
    }

    [Fact]
    public void Given_ProductWithSubcategoryButNoCategory_When_ToDetailsDto_Then_ReturnsDtoWithNullCategory()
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

        var dto = product.ToDetailsDto();

        dto.Should().NotBeNull();
        dto.Category.Should().BeNull();
        dto.Subcategory.Should().Be(subcategory.Name);
    }

    [Fact]
    public void Given_ProductWithoutSubcategory_When_ToCartItemDto_Then_ReturnsDtoWithNullSlugs()
    {
        var product = new Product(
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

        var dto = product.ToCartItemDto();

        dto.Should().NotBeNull();
        dto.CategorySlug.Should().BeNull();
        dto.SubcategorySlug.Should().BeNull();
    }

    [Fact]
    public void Given_ProductWithSubcategoryButNoCategory_When_ToCartItemDto_Then_ReturnsDtoWithNullCategorySlug()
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

        var dto = product.ToCartItemDto();

        dto.Should().NotBeNull();
        dto.CategorySlug.Should().BeNull();
        dto.SubcategorySlug.Should().Be(subcategory.Slug);
    }
}