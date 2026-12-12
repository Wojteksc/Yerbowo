namespace Yerbowo.Integration.Tests.Web.Controllers;

[Collection(IntegrationTestCollection.Name)]
public class AddressesControllerTest(IntegrationTestFixture fixture) : ApiTestBase(fixture)
{
    private static readonly Guid OtherUserId = Guid.Parse("99999999-9999-9999-9999-999999999999");

    [Fact]
    public async Task GetAddresses_Should_ReturnUnauthorized_When_UserIsAnonymous()
    {
        var response = await AnonymousClient.GetAsync($"/api/users/{User.Id}/addresses");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetAddresses_Should_ReturnUnauthorized_When_UserDoesNotMatchRouteUser()
    {
        var response = await Client.GetAsync($"/api/users/{OtherUserId}/addresses");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetAddresses_Should_ReturnCreatedAddresses()
    {
        Guid firstAddressId = await CreateAddressAsync();

        var secondAddress = CreateAddress() with
        {
            Alias = "Krakow 200",
            Place = "Krakow",
            PostCode = "30-001"
        };

        Guid secondAddressId = await Client.PostAsync<CreateAddressCommand, Guid>(
            $"api/users/{User.Id}/addresses",
            secondAddress);

        var addresses = await Client.GetAsync<List<AddressDto>>(
            $"api/users/{User.Id}/addresses");

        addresses.Should().HaveCount(2);
        addresses.Select(address => address.Id)
            .Should().BeEquivalentTo(new[] { firstAddressId, secondAddressId });
        addresses.Should().OnlyContain(address => address.UserId == User.Id);
    }

    [Fact]
    public async Task CreateAddress_Should_CreateCorrectly()
    {
        var address = CreateAddress();

        var response = await Client.SendJsonAsync(
            HttpMethod.Post,
            $"api/users/{User.Id}/addresses",
            address);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        Guid createdAddressId = await response.ReadAsAsync<Guid>();

        createdAddressId.Should().NotBeEmpty();

        var createdAddress = await Client.GetAsync<AddressDetailsDto>(
            $"api/users/{User.Id}/addresses/{createdAddressId}");

        createdAddress.Id.Should().Be(createdAddressId);
        createdAddress.Should().BeEquivalentTo(
            address,
            options => options.Excluding(command => command.RequestingUserId));
    }

    [Fact]
    public async Task CreateAddress_Should_IgnoreRequestingUserIdFromBody_AndUseRouteUser()
    {
        string otherUserEmail = $"other-create-address-user-{Guid.NewGuid()}@testemail.com";
        Guid otherUserId = await SeedUserAsync(otherUserEmail);

        var body = new
        {
            RequestingUserId = otherUserId,
            Alias = "Hijack attempt",
            FirstName = User.FirstName,
            LastName = User.LastName,
            Street = "Test",
            BuildingNumber = "1",
            ApartmentNumber = "",
            Place = "Warszawa",
            PostCode = "00-001",
            Phone = "000-000-000",
            Email = User.Email.Value,
            Nip = (string?)null,
            Company = (string?)null
        };

        var response = await Client.SendJsonAsync(
            HttpMethod.Post,
            $"api/users/{User.Id}/addresses",
            body);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        Guid createdAddressId = await response.ReadAsAsync<Guid>();

        var address = await Client.GetAsync<AddressDetailsDto>(
            $"api/users/{User.Id}/addresses/{createdAddressId}");

        address.UserId.Should().Be(User.Id);

        using var otherUserClient = await CreateAuthenticatedClientAsync(
            otherUserEmail,
            UserSeeder.DefaultPassword);

        var otherUserAddresses = await otherUserClient.GetAsync<List<AddressDto>>(
            $"api/users/{otherUserId}/addresses");

        otherUserAddresses.Should().BeEmpty(
            because: "body-provided user id must not change the address owner");
    }

    [Fact]
    public async Task UpdateAddress_Should_UpdateCorrectly()
    {
        Guid createdAddressId = await CreateAddressAsync();

        var addressCommand = new ChangeAddressCommand
        {
            Id = createdAddressId,
            RequestingUserId = User.Id,
            Alias = "updated 999",
            Email = "updated@updated999.pl",
            Phone = "123-123-123",
            BuildingNumber = "999A",
            ApartmentNumber = "99",
            Place = "Place updated",
            Street = "Street updated",
            FirstName = User.FirstName,
            LastName = User.LastName,
            PostCode = "00-321"
        };

        var response = await Client.PutAsync(
            $"/api/users/{User.Id}/addresses/{createdAddressId}",
            addressCommand);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var updatedAddress = await Client.GetAsync<AddressDetailsDto>(
            $"api/users/{User.Id}/addresses/{createdAddressId}");

        updatedAddress.Should().BeEquivalentTo(
            addressCommand,
            options => options.Excluding(command => command.RequestingUserId));
    }

    [Fact]
    public async Task DeleteAddress_Should_DeleteCorrectly()
    {
        Guid createdAddressId = await CreateAddressAsync();

        var deleteResponse = await Client.DeleteAsync(
            $"/api/users/{User.Id}/addresses/{createdAddressId}");

        var getResponse = await Client.GetAsync(
            $"api/users/{User.Id}/addresses/{createdAddressId}");

        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateAddress_WithMismatchedRouteAndBodyId_Should_ReturnBadRequest()
    {
        Guid createdAddressId = await CreateAddressAsync();

        var addressCommand = new ChangeAddressCommand
        {
            Id = Guid.NewGuid(),
            Alias = "mismatched",
            Email = User.Email,
            Phone = "123-123-123",
            BuildingNumber = "1",
            Place = "Warszawa",
            Street = "Test",
            FirstName = User.FirstName,
            LastName = User.LastName,
            PostCode = "00-001"
        };

        var response = await Client.SendJsonAsync(
            HttpMethod.Put,
            $"/api/users/{User.Id}/addresses/{createdAddressId}",
            addressCommand);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var address = await Client.GetAsync<AddressDetailsDto>(
            $"/api/users/{User.Id}/addresses/{createdAddressId}");

        address.Alias.Should().NotBe("mismatched");
    }

    [Fact]
    public async Task AddressEndpoints_Should_Not_Expose_AnotherUsersAddress()
    {
        Guid createdAddressId = await CreateAddressAsync();

        string otherUserEmail = $"other-address-user-{Guid.NewGuid()}@testemail.com";
        Guid otherUserId = await SeedUserAsync(otherUserEmail);

        using var otherUserClient = await CreateAuthenticatedClientAsync(
            otherUserEmail,
            UserSeeder.DefaultPassword);

        var getResponse = await otherUserClient.GetAsync(
            $"/api/users/{otherUserId}/addresses/{createdAddressId}");

        var updateResponse = await otherUserClient.SendJsonAsync(
            HttpMethod.Put,
            $"/api/users/{otherUserId}/addresses/{createdAddressId}",
            CreateChangeCommand(createdAddressId, "hijacked"));

        var deleteResponse = await otherUserClient.DeleteAsync(
            $"/api/users/{otherUserId}/addresses/{createdAddressId}");

        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var address = await Client.GetAsync<AddressDetailsDto>(
            $"/api/users/{User.Id}/addresses/{createdAddressId}");

        address.Id.Should().Be(createdAddressId);
        address.Alias.Should().NotBe("hijacked");
    }

    [Fact]
    public async Task UpdateMissingAddress_Should_ReturnBadRequest()
    {
        Guid addressId = Guid.NewGuid();

        var addressCommand = new ChangeAddressCommand
        {
            Id = addressId,
            Alias = "missing",
            Email = User.Email,
            Phone = "123-123-123",
            BuildingNumber = "1",
            Place = "Warszawa",
            Street = "Test",
            FirstName = User.FirstName,
            LastName = User.LastName,
            PostCode = "00-001"
        };

        var response = await Client.SendJsonAsync(
            HttpMethod.Put,
            $"/api/users/{User.Id}/addresses/{addressId}",
            addressCommand);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("address_not_found");
    }

    [Fact]
    public async Task DeleteMissingAddress_Should_ReturnBadRequest()
    {
        var response = await Client.DeleteAsync(
            $"/api/users/{User.Id}/addresses/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("address_not_found");
    }

    private CreateAddressCommand CreateAddress() => new()
    {
        RequestingUserId = User.Id,
        Alias = "Warszawa 100",
        FirstName = User.FirstName,
        LastName = User.LastName,
        Place = "Warszawa",
        PostCode = "00-001",
        Street = "test",
        BuildingNumber = "100",
        ApartmentNumber = "",
        Phone = "000-000-000",
        Email = User.Email,
    };

    private ChangeAddressCommand CreateChangeCommand(Guid addressId, string alias) => new()
    {
        Id = addressId,
        Alias = alias,
        Email = User.Email,
        Phone = "123-123-123",
        BuildingNumber = "1",
        Place = "Warszawa",
        Street = "Test",
        FirstName = User.FirstName,
        LastName = User.LastName,
        PostCode = "00-001"
    };

    private async Task<Guid> CreateAddressAsync()
    {
        return await Client.PostAsync<CreateAddressCommand, Guid>(
            $"api/users/{User.Id}/addresses",
            CreateAddress());
    }
}
