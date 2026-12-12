namespace Yerbowo.Integration.Tests.Web.Controllers;

[Collection(IntegrationTestCollection.Name)]
public class UsersControllerTest(IntegrationTestFixture fixture) : ApiTestBase(fixture)
{
    [Fact]
    public async Task GetUser_Should_ReturnUnauthorized_When_UserIsAnonymous()
    {
        var byIdResponse = await AnonymousClient.GetAsync($"api/users/{User.Id}");
        var byEmailResponse = await AnonymousClient.GetAsync($"api/users/{User.Email}");

        byIdResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        byEmailResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetUserById_Should_ReturnUserDetails()
    {
        var user = await Client.GetAsync<UserDetailsDto>($"api/users/{User.Id}");

        user.Id.Should().Be(User.Id);
        user.Email.Should().Be(User.Email);
        user.FirstName.Should().Be(User.FirstName);
        user.LastName.Should().Be(User.LastName);
        user.Role.Should().Be("admin");
    }

    [Fact]
    public async Task GetUserByEmail_Should_ReturnUserDetails()
    {
        var user = await Client.GetAsync<UserDetailsDto>($"api/users/{User.Email}");

        user.Id.Should().Be(User.Id);
        user.Email.Should().Be(User.Email);
        user.Role.Should().Be("admin");
    }

    [Fact]
    public async Task GetUser_Should_ReturnNotFound_When_UserBelongsToAnotherUser()
    {
        string otherUserEmail = $"other-get-user-{Guid.NewGuid()}@testemail.com";
        Guid otherUserId = await SeedUserAsync(otherUserEmail);

        var byIdResponse = await Client.GetAsync($"api/users/{otherUserId}");
        var byEmailResponse = await Client.GetAsync($"api/users/{otherUserEmail}");

        byIdResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
        byEmailResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateUser_Should_UpdateUserDetails()
    {
        string updatedEmail = $"updated-{Guid.NewGuid()}@testemail.com";

        var command = CreateChangeUserCommand(
            User.Id,
            email: updatedEmail,
            firstName: "Updated",
            lastName: "User",
            companyName: "Updated Company");

        var response = await Client.SendJsonAsync(
            HttpMethod.Put,
            $"api/users/{User.Id}",
            command);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var user = await Client.GetAsync<UserDetailsDto>($"api/users/{User.Id}");

        user.FirstName.Should().Be("Updated");
        user.LastName.Should().Be("User");
        user.CompanyName.Should().Be("Updated Company");
        user.Email.Should().Be(updatedEmail);
    }

    [Fact]
    public async Task UpdateUser_Should_IgnoreRequestingUserIdFromBody_AndUseAuthenticatedUser()
    {
        string otherUserEmail = $"other-update-requesting-{Guid.NewGuid()}@testemail.com";
        Guid otherUserId = await SeedUserAsync(otherUserEmail);

        const string updatedFirstName = "BodyIgnored";

        var body = new
        {
            Id = User.Id,
            RequestingUserId = otherUserId,
            FirstName = updatedFirstName,
            LastName = User.LastName,
            CompanyName = (string?)null,
            Email = User.Email.Value,
            ConfirmEmail = User.Email.Value,
            CurrentPassword = UserSeeder.DefaultPassword,
            NewPassword = (string?)null,
            ConfirmPassword = (string?)null
        };

        var response = await Client.SendJsonAsync(
            HttpMethod.Put,
            $"api/users/{User.Id}",
            body);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var user = await Client.GetAsync<UserDetailsDto>($"api/users/{User.Id}");

        user.FirstName.Should().Be(updatedFirstName);
        user.Email.Should().Be(User.Email);

        using var otherUserClient = await CreateAuthenticatedClientAsync(
            otherUserEmail,
            UserSeeder.DefaultPassword);

        var otherUser = await otherUserClient.GetAsync<UserDetailsDto>($"api/users/{otherUserId}");

        otherUser.FirstName.Should().Be("FirstName");
        otherUser.Email.Should().Be(otherUserEmail);
    }

    [Fact]
    public async Task UpdateUser_WithWrongCurrentPassword_Should_ReturnBadRequest()
    {
        var command = CreateChangeUserCommand(
            User.Id,
            email: User.Email,
            currentPassword: "wrong-password");

        var response = await Client.SendJsonAsync(
            HttpMethod.Put,
            $"api/users/{User.Id}",
            command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("user_password_is_incorrect");

        var user = await Client.GetAsync<UserDetailsDto>($"api/users/{User.Id}");

        user.FirstName.Should().Be(User.FirstName);
        user.Email.Should().Be(User.Email);
    }

    [Fact]
    public async Task UpdateUser_WithMismatchedRouteAndBodyId_Should_ReturnBadRequest()
    {
        var command = CreateChangeUserCommand(
            Guid.NewGuid(),
            email: User.Email,
            firstName: "Mismatched");

        var response = await Client.SendJsonAsync(
            HttpMethod.Put,
            $"api/users/{User.Id}",
            command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var user = await Client.GetAsync<UserDetailsDto>($"api/users/{User.Id}");

        user.FirstName.Should().Be(User.FirstName);
    }

    [Fact]
    public async Task UpdateUser_Should_ReturnBadRequest_When_TryingToUpdateAnotherUser()
    {
        string otherUserEmail = $"other-update-user-{Guid.NewGuid()}@testemail.com";
        Guid otherUserId = await SeedUserAsync(otherUserEmail);

        var command = CreateChangeUserCommand(
            otherUserId,
            email: otherUserEmail,
            firstName: "Hijacked");

        var response = await Client.SendJsonAsync(
            HttpMethod.Put,
            $"api/users/{otherUserId}",
            command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("user_not_found");

        using var otherUserClient = await CreateAuthenticatedClientAsync(
            otherUserEmail,
            UserSeeder.DefaultPassword);

        var otherUser = await otherUserClient.GetAsync<UserDetailsDto>($"api/users/{otherUserId}");

        otherUser.FirstName.Should().Be("FirstName");
        otherUser.Email.Should().Be(otherUserEmail);
    }

    [Fact]
    public async Task UpdateUser_WithNewPassword_Should_AllowLoginWithNewPassword()
    {
        const string newPassword = "new-secret";

        var command = CreateChangeUserCommand(
            User.Id,
            email: User.Email,
            newPassword: newPassword);

        var response = await Client.SendJsonAsync(
            HttpMethod.Put,
            $"api/users/{User.Id}",
            command);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        using var updatedClient = CreateHttpClient();

        var loginCommand = new LoginCommand
        {
            Email = User.Email,
            Password = newPassword
        };

        var (loginResponse, token) = await AuthHelper.LoginAsync(updatedClient, loginCommand);

        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        token.Token.Token.Should().NotBeNullOrWhiteSpace();
    }

    private static ChangeUserCommand CreateChangeUserCommand(
        Guid id,
        string email,
        string firstName = "FirstName",
        string lastName = "LastName",
        string? companyName = null,
        string currentPassword = UserSeeder.DefaultPassword,
        string? newPassword = null) => new()
    {
        Id = id,
        FirstName = firstName,
        LastName = lastName,
        CompanyName = companyName!,
        Email = email,
        ConfirmEmail = email,
        CurrentPassword = currentPassword,
        NewPassword = newPassword!,
        ConfirmPassword = newPassword!
    };
}
