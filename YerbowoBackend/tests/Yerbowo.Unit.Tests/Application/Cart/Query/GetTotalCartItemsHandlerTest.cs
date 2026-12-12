namespace Yerbowo.Unit.Tests.Application.Cart.Query;

public class GetTotalCartItemsHandlerTest
{
    [Fact]
    public async Task Given_CartWithMultipleItems_When_GetTotalCartItems_Then_ReturnsCorrectTotal()
    {
        var sessionData = GetSessionData();
        int expectedQuantity = 10;

        var sessionMock = SessionMockHelper.SetupSession(SessionKeys.CartSession, sessionData);
        var handler = CreateHandler(sessionMock);

        var result = await handler.Handle(new GetTotalCartItemsQuery(), CancellationToken.None);

        result.Should().Be(expectedQuantity, because: "total quantity should match expected");
    }

    private static GetTotalCartItemsHandler CreateHandler(Mock<ISession> sessionMock) =>
        new GetTotalCartItemsHandler(
            HttpContextAccessorFactory.Create(sessionMock));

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
}