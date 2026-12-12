namespace Yerbowo.Unit.Tests.Application.Addresses.Command;

public class ChangeAddressHandlerTest
{
    private readonly Mock<IAddressRepository> _addressRepositoryMock;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly ChangeAddressHandler _handler;

    public ChangeAddressHandlerTest()
    {
        _addressRepositoryMock = new Mock<IAddressRepository>();
        _localizer = StringLocalizerFactory.Create();
        _handler = new ChangeAddressHandler(_addressRepositoryMock.Object, _localizer);
    }

    [Fact]
    public async Task Given_ExistingAddress_When_ValidCommandProvided_Then_AllFieldsUpdated()
    {
        var existingAddress = AddressMother.Valid();
        var command = ChangeAddressCommandMother.WithChanges(existingAddress.Id);
        var expected = BuildExpectedAddress(existingAddress, command, includeOptional: true);

        SetupGetAddress(existingAddress);
        SetupUpdateAddress(existingAddress);

        await _handler.Handle(command, CancellationToken.None);

        VerifyGetAddressCalledOnce(existingAddress.Id);
        VerifyUpdateAddressCalledOnce(existingAddress);

        existingAddress.Should().BeEquivalentTo(expected, because: "all fields should be updated from command");
    }

    [Fact]
    public async Task Given_ExistingAddress_When_MinimalCommandProvided_Then_OnlyRequiredFieldsUpdated()
    {
        var existingAddress = AddressMother.Valid();
        var command = ChangeAddressCommandMother.Minimal(id: existingAddress.Id);
        var expected = BuildExpectedAddress(existingAddress, command, includeOptional: false);

        SetupGetAddress(existingAddress);
        SetupUpdateAddress(existingAddress);

        await _handler.Handle(command, CancellationToken.None);

        VerifyUpdateAddressCalledOnce(existingAddress);

        existingAddress.Should().BeEquivalentTo(expected, because: "only required fields should be updated, optional cleared");
    }

    [Fact]
    public async Task Given_AddressWithoutOptionalFields_When_CommandWithNipAndCompany_Then_OptionalFieldsUpdated()
    {
        var existingAddress = AddressMother.WithEmptyOptionalFields();
        var command = ChangeAddressCommandMother.WithOptionalFields(
            nip: "1234567890",
            company: "Test Corp",
            id: existingAddress.Id);

        SetupGetAddress(existingAddress);

        await _handler.Handle(command, CancellationToken.None);

        existingAddress.Nip.Should().Be("1234567890", because: "Nip should be set from command");
        existingAddress.Company.Should().Be("Test Corp", because: "Company should be set from command");
    }

    [Fact]
    public async Task Given_AddressWithOptionalFields_When_CommandWithNullOptionalFields_Then_OptionalFieldsCleared()
    {
        var existingAddress = AddressMother.WithNip(nip: "123", company: "Old Corp");
        var command = ChangeAddressCommandMother.WithChanges(
            existingAddress.Id,
            nip: null,
            company: null);

        SetupGetAddress(existingAddress);

        await _handler.Handle(command, CancellationToken.None);

        existingAddress.Nip.Should().BeNull(because: "null in command should clear Nip");
        existingAddress.Company.Should().BeNull(because: "null in command should clear Company");
    }

    

    [Fact]
    public async Task Given_AddressWithoutApartmentNumber_When_CommandWithApartmentNumber_Then_ApartmentNumberSet()
    {
        var existingAddress = AddressMother.WithEmptyOptionalFields();
        var command = ChangeAddressCommandMother.WithApartmentNumber(apartmentNumber: "42", id: existingAddress.Id);

        SetupGetAddress(existingAddress);

        await _handler.Handle(command, CancellationToken.None);

        existingAddress.ApartmentNumber.Should().Be("42", because: "ApartmentNumber should be set from command");
    }

    [Fact]
    public async Task Given_AddressWithApartmentNumber_When_CommandWithEmptyApartmentNumber_Then_ApartmentNumberCleared()
    {
        var existingAddress = AddressMother.WithApartmentNumber(apartmentNumber: "99");
        var command = ChangeAddressCommandMother.WithEmptyApartmentNumber(id: existingAddress.Id);

        SetupGetAddress(existingAddress);

        await _handler.Handle(command, CancellationToken.None);

        existingAddress.ApartmentNumber.Should().Be("", because: "empty string should clear ApartmentNumber");
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_NonExistingAddressId_When_HandlerExecuted_Then_ThrowsAddressNotFoundException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.AddressNotFound);
        var handler = new ChangeAddressHandler(_addressRepositoryMock.Object, localizer);

        var command = ChangeAddressCommandMother.Valid();

        SetupGetAddressReturnsNull(command.Id);

        var act = async () => await handler.Handle(command, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<AddressNotFoundException>(because: "address not found should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");

        VerifyUpdateAddressNeverCalled();
    }

    [Theory]
    [MemberData(nameof(ValidatedFieldCase.All), MemberType = typeof(ValidatedFieldCase))]
    public async Task Given_ExistingAddress_When_CommandWithInvalidValidatedField_Then_ThrowsArgumentException_And_EntityUnchanged(ValidatedFieldCase testCase)
    {
        var existingAddress = AddressMother.Valid();
        var originalSnapshot = CloneAddress(existingAddress);
        var command = ChangeAddressCommandMother.WithInvalidValue(testCase.FieldName, testCase.InvalidValue, existingAddress.Id);

        SetupGetAddress(existingAddress);

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>(because: $"{testCase.FieldName} with {testCase.Description} should be rejected")
            .WithMessage($"*{testCase.FieldName}*", because: "exception message should mention the field");

        VerifyUpdateAddressNeverCalled();
        existingAddress.Should().BeEquivalentTo(originalSnapshot, because: "entity should remain unchanged on validation failure");
    }

    [Fact]
    public async Task Given_ExistingAddress_When_HandlerExecuted_Then_GetAsyncCalledOnce()
    {
        var existingAddress = AddressMother.Valid();
        var command = ChangeAddressCommandMother.WithChanges(existingAddress.Id);

        SetupGetAddress(existingAddress);

        await _handler.Handle(command, CancellationToken.None);

        VerifyGetAddressCalledOnce(existingAddress.Id);
    }

    [Fact]
    public async Task Given_NonExistingAddress_When_HandlerExecuted_Then_UpdateAsyncNotCalled()
    {
        var command = ChangeAddressCommandMother.Valid();

        SetupGetAddressReturnsNull(command.Id);

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<AddressNotFoundException>();
        VerifyUpdateAddressNeverCalled();
    }

    [Fact]
    public async Task Given_CommandWithInvalidValidatedField_When_HandlerExecuted_Then_UpdateAsyncNotCalled()
    {
        var existingAddress = AddressMother.Valid();
        var command = ChangeAddressCommandMother.WithInvalidValue(nameof(ChangeAddressCommand.Alias), "", existingAddress.Id);

        SetupGetAddress(existingAddress);

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
        VerifyUpdateAddressNeverCalled();
    }

    [Fact]
    public async Task Given_AddressOwnedByAnotherUser_When_HandlerExecuted_Then_ThrowsAddressNotFoundException_AndDoesNotUpdate()
    {
        var existingAddress = AddressMother.Valid();
        var command = ChangeAddressCommandMother.WithChanges(existingAddress.Id) with
        {
            RequestingUserId = Guid.NewGuid()
        };

        SetupGetAddress(existingAddress);

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<AddressNotFoundException>(because: "another user's address must not be updated");
        VerifyUpdateAddressNeverCalled();
    }

    private void SetupGetAddress(Address address) =>
        _addressRepositoryMock.Setup(x => x.GetAsync(address.Id)).ReturnsAsync(address);

    private void SetupGetAddressReturnsNull(Guid id) =>
        _addressRepositoryMock.Setup(x => x.GetAsync(id)).ReturnsAsync((Address?)null);

    private void SetupUpdateAddress(Address address) =>
        _addressRepositoryMock.Setup(x => x.UpdateAsync(address)).Returns(Task.CompletedTask);

    private void VerifyGetAddressCalledOnce(Guid id) =>
        _addressRepositoryMock.Verify(x => x.GetAsync(id), Times.Once);

    private void VerifyUpdateAddressCalledOnce(Address address) =>
        _addressRepositoryMock.Verify(x => x.UpdateAsync(address), Times.Once);

    private void VerifyUpdateAddressNeverCalled() =>
        _addressRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<Address>()), Times.Never);

    private static Address BuildExpectedAddress(Address source, ChangeAddressCommand command, bool includeOptional)
    {
        var email = new Email(command.Email);
        var apartmentNumber = includeOptional ? command.ApartmentNumber : "";
        var nip = includeOptional ? command.Nip : null;
        var company = includeOptional ? command.Company : null;

        return new Address(
            source.Id,
            source.UserId,
            command.Alias,
            command.FirstName,
            command.LastName,
            command.Street,
            command.BuildingNumber,
            apartmentNumber,
            command.Place,
            command.PostCode,
            command.Phone,
            email,
            nip,
            company);
    }

    private static Address CloneAddress(Address source) =>
        new Address(
            source.Id,
            source.UserId,
            source.Alias,
            source.FirstName,
            source.LastName,
            source.Street,
            source.BuildingNumber,
            source.ApartmentNumber,
            source.Place,
            source.PostCode,
            source.Phone,
            source.Email,
            source.Nip,
            source.Company);
}