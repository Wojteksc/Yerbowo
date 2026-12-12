namespace Yerbowo.Unit.Tests.Helpers;

public static class SessionMockHelper
{
    public static Mock<ISession> SetupSession(string? key = null, object? testObject = null)
    {
        var sessionMock = new Mock<ISession>();

        if (testObject != null && key != null)
        {
            var value = SerializerHelper.SerializeObjectToBytes(testObject);
            sessionMock.Setup(s => s.Set(key, It.IsAny<byte[]>())).Callback<string, byte[]>((_, bytes) => value = bytes);
            sessionMock.Setup(s => s.TryGetValue(key, out value)).Returns(true);
        }

        return sessionMock;
    }

    public static void VerifyCartSaved(Mock<ISession> sessionMock, IEnumerable<CartItemDto> expectedProducts)
    {
        var setInvocation = sessionMock.Invocations
            .SingleOrDefault(i => i.Method.Name == nameof(ISession.Set)
                                  && i.Arguments.Count == 2
                                  && i.Arguments[0] as string == SessionKeys.CartSession);

        setInvocation.Should().NotBeNull(because: "cart should be persisted in session");

        var bytes = setInvocation!.Arguments[1] as byte[];
        bytes.Should().NotBeNull();

        var savedProducts = SerializerHelper.DeserializeObjectFromBytes<List<CartItemDto>>(bytes!);

        savedProducts.Should().NotBeNull();
        savedProducts!.Should().BeEquivalentTo(expectedProducts);
    }
}
