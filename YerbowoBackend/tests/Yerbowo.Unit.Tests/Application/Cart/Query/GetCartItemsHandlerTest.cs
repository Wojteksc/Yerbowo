namespace Yerbowo.Unit.Tests.Application.Cart.Query;

public class GetCartItemsHandlerTest
{
    private readonly Guid _productId1 = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private readonly Guid _productId2 = Guid.Parse("00000000-0000-0000-0000-000000000002");
    private readonly Guid _productId3 = Guid.Parse("00000000-0000-0000-0000-000000000003");

    [Fact]
    public async Task Given_CartWithMultipleProducts_When_GetCartItems_Then_ReturnsCartDto()
    {
        var sessionData = GetSessionData();
        var expectedData = GetExpectedData();

        var productRepositoryMock = new Mock<IProductRepository>();
        SetupGetByIds(productRepositoryMock);

        var sessionMock = SessionMockHelper.SetupSession(SessionKeys.CartSession, sessionData);
        var handler = CreateHandler(productRepositoryMock, sessionMock);

        var result = await handler.Handle(new GetCartItemsQuery(), CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedData, because: "returned cart should match expected data");
    }

    private void SetupGetByIds(Mock<IProductRepository> mock)
    {
        var products = new List<Product>
        {
            CreateProductWithSubcategory(_productId1, "code1", "name1", "description1", 34m, 34m, 10, ProductState.None, "image1.png"),
            CreateProductWithSubcategory(_productId2, "code2", "name2", "description2", 25.99m, 22m, 20, ProductState.None, "image2.png"),
            CreateProductWithSubcategory(_productId3, "code3", "name3", "description3", 19.99m, 18.99m, 9, ProductState.None, "image3.png")
        };

        mock
            .Setup(x => x.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>()))
            .ReturnsAsync(products);
    }

    private static Product CreateProductWithSubcategory(Guid id, string code, string name, string description, decimal price, decimal oldPrice, int stock, ProductState state, string image)
    {
        var category = new Category(Guid.Parse("20000000-0000-0000-0000-000000000001"), "Test Category", "Description", "category-image.png");
        var subcategory = new Subcategory(Guid.Parse("10000000-0000-0000-0000-000000000001"), Guid.Parse("20000000-0000-0000-0000-000000000001"), "Test Subcategory", "Description", "sub-image.png");
        ProductMother.AttachCategory(subcategory, category);

        var product = ProductMother.Valid(id: id, subcategoryId: Guid.Parse("10000000-0000-0000-0000-000000000001"), code: code, name: name, description: description, price: price, oldPrice: oldPrice, stock: stock, state: state, image: image);
        ProductMother.AttachSubcategory(product, subcategory);
        return product;
    }

    private GetCartItemsHandler CreateHandler(Mock<IProductRepository> productRepositoryMock, Mock<ISession> sessionMock) =>
        new GetCartItemsHandler(
            HttpContextAccessorFactory.Create(sessionMock),
            productRepositoryMock.Object);

    private static List<CartItemDto> GetSessionData()
    {
        return new List<CartItemDto>
        {
            new CartItemDto
            {
                Product = new CartProductItemDto
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                    Code = "code1",
                    Name = "name1",
                    Description = "description1",
                    Price = 34m,
                    OldPrice = 34m,
                    Stock = 10,
                    State = ProductState.None,
                    Image = "image1.png",
                    Slug = "name1".ToSlug()
                },
                Quantity = 5
            },
            new CartItemDto
            {
                Product = new CartProductItemDto
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                    Code = "code2",
                    Name = "name2",
                    Description = "description2",
                    Price = 25.99m,
                    OldPrice = 22m,
                    Stock = 20,
                    State = ProductState.None,
                    Image = "image2.png",
                    Slug = "name2".ToSlug()
                },
                Quantity = 4
            },
            new CartItemDto
            {
                Product = new CartProductItemDto
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                    Code = "code3",
                    Name = "name3",
                    Description = "description3",
                    Price = 19.99m,
                    OldPrice = 18.99m,
                    Stock = 9,
                    State = ProductState.None,
                    Image = "image3.png",
                    Slug = "name3".ToSlug()
                },
                Quantity = 1
            }
        };
    }

    private static CartDto GetExpectedData()
    {
        var sessionData = GetSessionData();
        var itemsWithSlugs = sessionData.Select(item => new CartItemDto
        {
            Product = new CartProductItemDto
            {
                Id = item.Product.Id,
                Code = item.Product.Code,
                Name = item.Product.Name,
                Description = item.Product.Description,
                Price = item.Product.Price,
                OldPrice = item.Product.OldPrice,
                Stock = item.Product.Stock,
                State = item.Product.State,
                Image = item.Product.Image,
                Slug = item.Product.Name.ToSlug(),
                CategorySlug = "test-category",
                SubcategorySlug = "test-subcategory"
            },
            Quantity = item.Quantity
        }).ToList();
        
        return new CartDto
        {
            TotalItems = 10,
            Sum = 34m * 5 + 25.99m * 4 + 19.99m,
            Items = itemsWithSlugs
        };
    }
}