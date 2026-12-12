namespace Yerbowo.Unit.Tests.Application.Addresses.Query;

public class GetAddressesByUserIdHandlerTest
{
    private readonly Mock<IAddressRepository> _addressRepositoryMock;
    private readonly GetAddressesByUserIdHandler _handler;

    public GetAddressesByUserIdHandlerTest()
    {
        _addressRepositoryMock = new Mock<IAddressRepository>();
        _handler = new GetAddressesByUserIdHandler(_addressRepositoryMock.Object);
    }

    [Fact]
    public async Task Given_UserWithAddresses_When_HandlerExecuted_Then_ReturnsAddressDtos()
    {
        var userId = Guid.NewGuid();
        var address1 = AddressMother.Valid(userId: userId);
        var address2 = AddressMother.Valid(userId: userId);
        var query = new GetAddressesByUserIdQuery(userId);
        var expected = new[] { BuildExpectedDto(address1), BuildExpectedDto(address2) };

        SetupGetAddresses(userId, address1, address2);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expected, because: "returned DTOs should match addresses");
        VerifyGetAddressesCalledOnce(userId);
    }

    [Fact]
    public async Task Given_UserWithAddressesIncludingOptionalFields_When_HandlerExecuted_Then_ReturnsDtosWithOptionalFields()
    {
        var userId = Guid.NewGuid();
        var address1 = AddressMother.WithNip(nip: "1234567890", company: "Corp A", userId: userId);
        var address2 = AddressMother.WithApartmentNumber(apartmentNumber: "42", userId: userId);
        var query = new GetAddressesByUserIdQuery(userId);
        var expected = new[] { BuildExpectedDto(address1), BuildExpectedDto(address2) };

        SetupGetAddresses(userId, address1, address2);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expected, because: "returned DTOs should include optional fields");
        
        var resultList = result.ToList();
        resultList[0].Nip.Should().Be("1234567890", because: "first address Nip should be returned");
        resultList[0].Company.Should().Be("Corp A", because: "first address Company should be returned");
        resultList[1].ApartmentNumber.Should().Be("42", because: "second address ApartmentNumber should be returned");
        
        VerifyGetAddressesCalledOnce(userId);
    }

    [Fact]
    public async Task Given_UserWithAddressesWithNullOptionalFields_When_HandlerExecuted_Then_ReturnsDtosWithNullOptionalFields()
    {
        var userId = Guid.NewGuid();
        var address1 = AddressMother.WithEmptyOptionalFields(userId: userId);
        var address2 = AddressMother.WithEmptyOptionalFields(userId: userId);
        var query = new GetAddressesByUserIdQuery(userId);
        var expected = new[] { BuildExpectedDto(address1), BuildExpectedDto(address2) };

        SetupGetAddresses(userId, address1, address2);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expected, because: "returned DTOs should have null optional fields");
        
        var resultList = result.ToList();
        resultList[0].Nip.Should().BeNull(because: "Nip should be null when not set");
        resultList[0].Company.Should().BeNull(because: "Company should be null when not set");
        resultList[0].ApartmentNumber.Should().Be("", because: "ApartmentNumber should be empty when not set");
        
        VerifyGetAddressesCalledOnce(userId);
    }

    [Fact]
    public async Task Given_UserWithoutAddresses_When_HandlerExecuted_Then_ReturnsEmptyList()
    {
        var userId = Guid.NewGuid();
        var query = new GetAddressesByUserIdQuery(userId);

        SetupGetAddresses(userId);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEmpty(because: "user without addresses should return empty list");
        VerifyGetAddressesCalledOnce(userId);
    }

    [Fact]
    public async Task Given_AddressesForDifferentUsers_When_HandlerExecuted_Then_ReturnsOnlyUserAddresses()
    {
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var address1 = AddressMother.Valid(userId: userId);
        var address2 = AddressMother.Valid(userId: otherUserId);
        var query = new GetAddressesByUserIdQuery(userId);
        var expected = new[] { BuildExpectedDto(address1) };

        SetupGetAddresses(userId, address1);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expected, because: "only addresses for the requested user should be returned");
        VerifyGetAddressesCalledOnce(userId);
    }

    private void SetupGetAddresses(Guid userId, params Address[] addresses) =>
        _addressRepositoryMock
            .Setup(x => x.GetAddresses(userId))
            .ReturnsAsync(addresses.ToList());

    private void VerifyGetAddressesCalledOnce(Guid userId) =>
        _addressRepositoryMock.Verify(x => x.GetAddresses(userId), Times.Once);

    private static AddressDto BuildExpectedDto(Address address) => new()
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