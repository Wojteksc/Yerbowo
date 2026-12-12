namespace Yerbowo.Integration.Tests.Web.Controllers;

[Collection(IntegrationTestCollection.Name)]
public class AuthControllerTest(IntegrationTestFixture fixture) : ApiTestBase(fixture)
{
    private const string PrimaryPassword = "secret";

    [Fact]
    public async Task SocialLogin_Should_ReturnTokenAndCreateUser()
    {
        string email = $"social-{Guid.NewGuid()}@testemail.com";

        var socialLoginCommand = new SocialLoginCommand
        {
            Email = email,
            Provider = "GOOGLE",
            FirstName = "Auth Name",
            LastName = "Auth Surname"
        };

        var response = await AuthHelper.SocialLoginAsync(AnonymousClient, socialLoginCommand);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var tokenDto = await response.ReadAsAsync<ResponseToken>();

        tokenDto.Token.Token.Should().NotBeNullOrWhiteSpace();

        var user = await GetUserAsync(email);

        user.Should().NotBeNull();
        user!.Provider.Should().Be("GOOGLE");
        user.FirstName.Should().Be(socialLoginCommand.FirstName);
        user.LastName.Should().Be(socialLoginCommand.LastName);
    }

    [Fact]
    public async Task Login_Should_ReturnToken()
    {
        string email = $"login-{Guid.NewGuid()}@testemail.com";

        await RegisterScenario(email);
        await ConfirmEmailScenario(email);

        var (response, tokenDto) = await LoginScenario(email);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        tokenDto.Token.Token.Should().NotBeNullOrWhiteSpace();

        var userDb = await GetUserAsync(email);

        userDb.Should().NotBeNull();
        AssertTokenContainsUser(tokenDto.Token.Token, userDb!.Id, email);

        AuthHelper.SetToken(AnonymousClient, tokenDto.Token.Token);

        var user = await AnonymousClient.GetAsync<UserDetailsDto>($"api/users/{email}");

        user.Email.Should().Be(email);
        user.Role.Should().Be("user");
    }

    [Fact]
    public async Task Login_WithInvalidPassword_Should_ReturnBadRequest()
    {
        string email = $"invalid-password-{Guid.NewGuid()}@testemail.com";

        await RegisterScenario(email);
        await ConfirmEmailScenario(email);

        var loginCommand = new LoginCommand
        {
            Email = email,
            Password = "wrong-password"
        };

        var response = await AnonymousClient.SendJsonAsync(
            HttpMethod.Post,
            "api/auth/login",
            loginCommand);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("user_invalid_credentails");
    }

    [Fact]
    public async Task Login_WithUnconfirmedEmail_Should_ReturnBadRequest()
    {
        string email = $"unconfirmed-{Guid.NewGuid()}@testemail.com";

        await RegisterScenario(email);

        var loginCommand = new LoginCommand
        {
            Email = email,
            Password = PrimaryPassword
        };

        var response = await AnonymousClient.SendJsonAsync(
            HttpMethod.Post,
            "api/auth/login",
            loginCommand);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("user_registration_was_not_confirmed");
    }

    [Fact]
    public async Task ConfirmEmail_WithInvalidToken_Should_ReturnBadRequest()
    {
        string email = $"confirm-invalid-{Guid.NewGuid()}@testemail.com";

        await RegisterScenario(email);

        var response = await AuthHelper.ConfirmEmailAsync(
            AnonymousClient,
            new ConfirmRegistrationEmailCommand(email, "invalid-token"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("invalid_token");

        var user = await GetUserAsync(email);

        user!.VerifiedAt.Should().BeNull();
    }

    [Fact]
    public async Task ConfirmEmail_WhenAlreadyConfirmed_Should_ReturnBadRequest()
    {
        string email = $"confirm-twice-{Guid.NewGuid()}@testemail.com";

        await RegisterScenario(email);
        await ConfirmEmailScenario(email);

        string verificationToken;

        await using (var scope = ScopeFactory.CreateAsyncScope())
        {
            var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
            var user = await userRepository.GetByEmailAsync(email);
            verificationToken = user!.VerificationToken;
        }

        var response = await AuthHelper.ConfirmEmailAsync(
            AnonymousClient,
            new ConfirmRegistrationEmailCommand(email, verificationToken));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("email_was_already_confirmed");
    }

    [Fact]
    public async Task SocialLogin_WithoutEmail_Should_ReturnBadRequest()
    {
        var socialLoginCommand = new SocialLoginCommand
        {
            Email = null!,
            Provider = "GOOGLE",
            FirstName = "No",
            LastName = "Email"
        };

        var response = await AuthHelper.SocialLoginAsync(AnonymousClient, socialLoginCommand);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("user_has_no_email");
    }

    [Fact]
    public async Task Register_WithExistingEmail_Should_ReturnBadRequest()
    {
        string email = $"existing-{Guid.NewGuid()}@testemail.com";

        await RegisterScenario(email);

        var response = await AuthHelper.RegisterAsync(
            AnonymousClient,
            CreateRegisterCommand(email));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("email_is_already_in_use");
    }

    private async Task RegisterScenario(string email)
    {
        var response = await AuthHelper.RegisterAsync(
            AnonymousClient,
            CreateRegisterCommand(email));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private async Task ConfirmEmailScenario(string email)
    {
        string verificationToken;

        await using (var scope = ScopeFactory.CreateAsyncScope())
        {
            var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();

            var userDb = await userRepository.GetByEmailAsync(email)
                ?? throw new InvalidOperationException($"User '{email}' was not found.");

            verificationToken = userDb.VerificationToken;
        }

        var confirmEmailCommand = new ConfirmRegistrationEmailCommand(email, verificationToken);

        var response = await AuthHelper.ConfirmEmailAsync(AnonymousClient, confirmEmailCommand);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var confirmedUser = await GetUserAsync(email);

        confirmedUser.Should().NotBeNull();
        confirmedUser!.VerifiedAt.Should().NotBeNull();
    }

    private async Task<(HttpResponseMessage Response, ResponseToken Token)> LoginScenario(string email)
    {
        var loginCommand = new LoginCommand
        {
            Email = email,
            Password = PrimaryPassword
        };

        return await AuthHelper.LoginAsync(AnonymousClient, loginCommand);
    }

    private async Task<User?> GetUserAsync(string email)
    {
        await using var scope = ScopeFactory.CreateAsyncScope();

        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        return await userRepository.GetByEmailAsync(email);
    }

    private static void AssertTokenContainsUser(string token, Guid userId, string email)
    {
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        jwt.Claims.Should().ContainSingle(claim => claim.Type == JwtRegisteredClaimNames.Sub)
            .Which.Value.Should().Be(userId.ToString());
        jwt.Claims.Should().ContainSingle(claim => claim.Type == JwtRegisteredClaimNames.UniqueName)
            .Which.Value.Should().Be(email);
    }

    private static RegisterCommand CreateRegisterCommand(string email) => new()
    {
        Email = email,
        ConfirmEmail = email,
        Password = PrimaryPassword,
        ConfirmPassword = PrimaryPassword,
        FirstName = "FirstTest",
        LastName = "LastTest",
    };
}
