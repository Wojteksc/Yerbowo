namespace Yerbowo.Unit.Tests.Application.Addresses.Query;

public class GetAddressByIdHandlerTest
{
    private readonly Mock<IAddressRepository> _addressRepositoryMock;
    private readonly GetAddressByIdHandler _handler;

    public GetAddressByIdHandlerTest()
    {
        _addressRepositoryMock = new Mock<IAddressRepository>();
        _handler = new GetAddressByIdHandler(_addressRepositoryMock.Object);
    }

    [Fact]
    public async Task Given_ExistingAddressId_When_HandlerExecuted_Then_ReturnsAddressDetailsDto()
    {
        var address = AddressMother.Valid();
        var query = new GetAddressByIdQuery(address.Id, address.UserId);
        var expected = BuildExpectedDetailsDto(address);

        SetupGetAddress(address);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expected, because: "returned DTO should match address data");
        VerifyGetAddressCalledOnce(address.Id);
    }

    [Fact]
    public async Task Given_ExistingAddressWithOptionalFields_When_HandlerExecuted_Then_ReturnsDtoWithOptionalFields()
    {
        var address = AddressMother.WithNip(nip: "1234567890", company: "Test Corp");
        var query = new GetAddressByIdQuery(address.Id, address.UserId);
        var expected = BuildExpectedDetailsDto(address);

        SetupGetAddress(address);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expected, because: "returned DTO should include optional fields");
        result!.Nip.Should().Be("1234567890", because: "Nip should be returned");
        result.Company.Should().Be("Test Corp", because: "Company should be returned");
        VerifyGetAddressCalledOnce(address.Id);
    }

    [Fact]
    public async Task Given_ExistingAddressWithNullOptionalFields_When_HandlerExecuted_Then_ReturnsDtoWithNullOptionalFields()
    {
        var address = AddressMother.WithEmptyOptionalFields();
        var query = new GetAddressByIdQuery(address.Id, address.UserId);
        var expected = BuildExpectedDetailsDto(address);

        SetupGetAddress(address);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expected, because: "returned DTO should have null optional fields");
        result!.Nip.Should().BeNull(because: "Nip should be null when not set");
        result.Company.Should().BeNull(because: "Company should be null when not set");
        result.ApartmentNumber.Should().Be("", because: "ApartmentNumber should be empty when not set");
        VerifyGetAddressCalledOnce(address.Id);
    }

    [Fact]
    public async Task Given_ExistingAddressWithApartmentNumber_When_HandlerExecuted_Then_ReturnsDtoWithApartmentNumber()
    {
        var address = AddressMother.WithApartmentNumber(apartmentNumber: "42");
        var query = new GetAddressByIdQuery(address.Id, address.UserId);
        var expected = BuildExpectedDetailsDto(address);

        SetupGetAddress(address);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result!.ApartmentNumber.Should().Be("42", because: "ApartmentNumber should be returned");
        VerifyGetAddressCalledOnce(address.Id);
    }

    [Fact]
    public async Task Given_NonExistingAddressId_When_HandlerExecuted_Then_ReturnsNull()
    {
        var query = new GetAddressByIdQuery(Guid.NewGuid(), Guid.NewGuid());

        SetupGetAddressReturnsNull(query.Id);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().BeNull(because: "non-existing address should return null");
        VerifyGetAddressCalledOnce(query.Id);
    }

    [Fact]
    public async Task Given_AddressOwnedByAnotherUser_When_HandlerExecuted_Then_ReturnsNull()
    {
        var address = AddressMother.Valid();
        var query = new GetAddressByIdQuery(address.Id, Guid.NewGuid());

        SetupGetAddress(address);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().BeNull(because: "address owned by another user must not be exposed");
        VerifyGetAddressCalledOnce(address.Id);
    }

    private void SetupGetAddress(Address address) =>
        _addressRepositoryMock.Setup(x => x.GetAsync(address.Id)).ReturnsAsync(address);

    private void SetupGetAddressReturnsNull(Guid id) =>
        _addressRepositoryMock.Setup(x => x.GetAsync(id)).ReturnsAsync((Address?)null);

    private void VerifyGetAddressCalledOnce(Guid id) =>
        _addressRepositoryMock.Verify(x => x.GetAsync(id), Times.Once);

    private static AddressDetailsDto BuildExpectedDetailsDto(Address address) => new()
    {
        Id = address.Id,
        UserId = address.UserId,
        Alias = address.Alias,
        FirstName = address.FirstName,
        LastName = address.LastName,
        Street = address.Street,
        BuildingNumber = address.BuildingNumber,
        ApartmentNumber = address.ApartmentNumber,
        Place = address.Place,
        PostCode = address.PostCode,
        Phone = address.Phone,
        Email = address.Email.Value,
        Nip = address.Nip,
        Company = address.Company
    };
}