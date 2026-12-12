namespace Yerbowo.Unit.Tests.Application.Addresses.Command;

public class RemoveAddressHandlerTest
{
    private readonly Mock<IAddressRepository> _addressRepositoryMock;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly RemoveAddressHandler _handler;

    public RemoveAddressHandlerTest()
    {
        _addressRepositoryMock = new Mock<IAddressRepository>();
        _localizer = StringLocalizerFactory.Create();
        _handler = new RemoveAddressHandler(_addressRepositoryMock.Object, _localizer);
    }

    [Fact]
    public async Task Given_ExistingAddress_When_HandlerExecuted_Then_AddressRemoved()
    {
        var address = AddressMother.Valid();
        var request = new RemoveAddressCommand(address.Id, address.UserId);

        SetupGetAddress(address);
        SetupRemoveAddress(address);

        await _handler.Handle(request, CancellationToken.None);

        VerifyGetAddressCalledOnce(address.Id);
        VerifyRemoveAddressCalledOnce(address);
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_NonExistingAddressId_When_HandlerExecuted_Then_ThrowsAddressNotFoundException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.AddressNotFound);
        var handler = new RemoveAddressHandler(_addressRepositoryMock.Object, localizer);

        var request = new RemoveAddressCommand(Guid.NewGuid(), Guid.NewGuid());

        SetupGetAddressReturnsNull(request.Id);

        var act = async () => await handler.Handle(request, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<AddressNotFoundException>(because: "non-existing address should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");

        VerifyRemoveAddressNeverCalled();
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_AlreadyRemovedAddress_When_HandlerExecuted_Then_ThrowsAddressNotFoundException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.AddressNotFound);
        var handler = new RemoveAddressHandler(_addressRepositoryMock.Object, localizer);

        var address = AddressMother.Valid();
        address.Remove();
        var request = new RemoveAddressCommand(address.Id, address.UserId);

        SetupGetAddress(address);

        var act = async () => await handler.Handle(request, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<AddressNotFoundException>(because: "already removed address should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");

        VerifyRemoveAddressNeverCalled();
    }

    [Fact]
    public async Task Given_AddressOwnedByAnotherUser_When_HandlerExecuted_Then_ThrowsAddressNotFoundException_AndDoesNotRemove()
    {
        var address = AddressMother.Valid();
        var request = new RemoveAddressCommand(address.Id, Guid.NewGuid());

        SetupGetAddress(address);

        var act = async () => await _handler.Handle(request, CancellationToken.None);

        await act.Should().ThrowAsync<AddressNotFoundException>(because: "another user's address must not be removed");
        VerifyRemoveAddressNeverCalled();
    }

    private void SetupGetAddress(Address address) =>
        _addressRepositoryMock.Setup(x => x.GetAsync(address.Id)).ReturnsAsync(address);

    private void SetupGetAddressReturnsNull(Guid id) =>
        _addressRepositoryMock.Setup(x => x.GetAsync(id)).ReturnsAsync((Address?)null);

    private void SetupRemoveAddress(Address address) =>
        _addressRepositoryMock.Setup(x => x.RemoveAsync(address)).Returns(Task.CompletedTask);

    private void VerifyGetAddressCalledOnce(Guid id) =>
        _addressRepositoryMock.Verify(x => x.GetAsync(id), Times.Once);

    private void VerifyRemoveAddressCalledOnce(Address address) =>
        _addressRepositoryMock.Verify(x => x.RemoveAsync(address), Times.Once);

    private void VerifyRemoveAddressNeverCalled() =>
        _addressRepositoryMock.Verify(x => x.RemoveAsync(It.IsAny<Address>()), Times.Never);
}