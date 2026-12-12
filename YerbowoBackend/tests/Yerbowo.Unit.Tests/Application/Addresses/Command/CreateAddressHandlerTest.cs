namespace Yerbowo.Unit.Tests.Application.Addresses.Command;

public class CreateAddressHandlerTest
{
    private readonly Mock<IAddressRepository> _addressRepositoryMock;
    private readonly Mock<IIdGenerator> _idGeneratorMock;
    private readonly CreateAddressHandler _handler;

    public CreateAddressHandlerTest()
    {
        _addressRepositoryMock = new Mock<IAddressRepository>();
        _idGeneratorMock = new Mock<IIdGenerator>();
        _handler = new CreateAddressHandler(_addressRepositoryMock.Object, _idGeneratorMock.Object);
    }

    [Fact]
    public async Task Given_ValidCommand_When_HandlerExecuted_Then_AddressCreatedAndReturned()
    {
        var userId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        var command = CreateAddressCommandMother.Valid(userId: userId);

        _idGeneratorMock.Setup(x => x.Generate()).Returns(addressId);

        Address? capturedAddress = null;
        _addressRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Address>()))
            .Callback<Address>(a => capturedAddress = a)
            .Returns(Task.CompletedTask);

        var resultId = await _handler.Handle(command, CancellationToken.None);

        resultId.Should().Be(addressId, because: "handler should return generated address ID");
        capturedAddress.Should().NotBeNull(because: "address should be added to repository");
        capturedAddress!.Should().BeEquivalentTo(BuildExpectedAddress(command, addressId, userId), because: "created address should match command data");
        
        _addressRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Address>()), Times.Once);
    }

    [Fact]
    public async Task Given_CommandWithOptionalFields_When_HandlerExecuted_Then_OptionalFieldsSet()
    {
        var userId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        var command = CreateAddressCommandMother.Valid(
            userId: userId,
            nip: "1234567890",
            company: "Test Corp");

        _idGeneratorMock.Setup(x => x.Generate()).Returns(addressId);

        Address? capturedAddress = null;
        _addressRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Address>()))
            .Callback<Address>(a => capturedAddress = a)
            .Returns(Task.CompletedTask);

        await _handler.Handle(command, CancellationToken.None);

        capturedAddress!.Should().BeEquivalentTo(BuildExpectedAddress(command, addressId, userId), because: "optional fields should be set from command");
    }

    [Fact]
    public async Task Given_CommandWithoutOptionalFields_When_HandlerExecuted_Then_OptionalFieldsAreNullOrEmpty()
    {
        var userId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        var command = CreateAddressCommandMother.Minimal(userId: userId);

        _idGeneratorMock.Setup(x => x.Generate()).Returns(addressId);

        Address? capturedAddress = null;
        _addressRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Address>()))
            .Callback<Address>(a => capturedAddress = a)
            .Returns(Task.CompletedTask);

        await _handler.Handle(command, CancellationToken.None);

        capturedAddress!.Nip.Should().BeNull(because: "Nip should be null when not provided");
        capturedAddress.Company.Should().BeNull(because: "Company should be null when not provided");
        capturedAddress.ApartmentNumber.Should().Be("", because: "ApartmentNumber should be empty when not provided");
    }

    [Theory]
    [MemberData(nameof(ValidatedFieldCase.All), MemberType = typeof(ValidatedFieldCase))]
    public async Task Given_CommandWithInvalidValidatedField_When_HandlerExecuted_Then_ThrowsArgumentException_And_NoAddressAdded(ValidatedFieldCase testCase)
    {
        var userId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        var command = CreateAddressCommandMother.WithInvalidValue(testCase.FieldName, testCase.InvalidValue, userId);

        _idGeneratorMock.Setup(x => x.Generate()).Returns(addressId);

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>(because: $"{testCase.FieldName} with {testCase.Description} should be rejected")
            .WithMessage($"*{testCase.FieldName}*", because: "exception message should mention the field");

        _addressRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Address>()), Times.Never);
    }

    [Fact]
    public async Task Given_ValidCommand_When_HandlerExecuted_Then_AddAsyncCalledOnce()
    {
        var userId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        var command = CreateAddressCommandMother.Valid(userId: userId);

        _idGeneratorMock.Setup(x => x.Generate()).Returns(addressId);
        _addressRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Address>())).Returns(Task.CompletedTask);

        await _handler.Handle(command, CancellationToken.None);

        _addressRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Address>()), Times.Once);
    }

    [Fact]
    public async Task Given_CommandWithInvalidValidatedField_When_HandlerExecuted_Then_AddAsyncNotCalled()
    {
        var userId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        var command = CreateAddressCommandMother.WithInvalidValue(nameof(CreateAddressCommand.Alias), "", userId);

        _idGeneratorMock.Setup(x => x.Generate()).Returns(addressId);

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
        _addressRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Address>()), Times.Never);
    }

    private static Address BuildExpectedAddress(CreateAddressCommand command, Guid addressId, Guid userId) => new(
        addressId,
        userId,
        command.Alias,
        command.FirstName,
        command.LastName,
        command.Street,
        command.BuildingNumber,
        command.ApartmentNumber,
        command.Place,
        command.PostCode,
        command.Phone,
        new Email(command.Email),
        command.Nip,
        command.Company);
}