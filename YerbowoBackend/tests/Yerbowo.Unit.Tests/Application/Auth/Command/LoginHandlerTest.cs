namespace Yerbowo.Unit.Tests.Application.Auth.Command;

public class LoginHandlerTest
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IPasswordManager> _passwordManagerMock;
    private readonly Mock<ITokenGenerator> _tokenGeneratorMock;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly LoginHandler _handler;

    public LoginHandlerTest()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _passwordManagerMock = new Mock<IPasswordManager>();
        _tokenGeneratorMock = new Mock<ITokenGenerator>();
        _localizer = StringLocalizerFactory.Create();
        _handler = new LoginHandler(_userRepositoryMock.Object, _passwordManagerMock.Object, _tokenGeneratorMock.Object, _localizer);
    }

    [Fact]
    public async Task Given_ValidCredentialsAndVerifiedUser_When_HandlerExecuted_Then_ReturnsToken()
    {
        var user = UserMother.Valid();
        user.SetVerificationDate(DateTime.UtcNow);
        var command = LoginCommandMother.Valid(email: user.Email.Value);
        var token = new TokenDto("test-token");

        SetupUserFound(user);
        SetupPasswordValidation(command.Password, user.Password, true);
        SetupTokenGeneration(user.Id, user.Email.Value, user.Role, token);

        var response = await _handler.Handle(command, CancellationToken.None);

        VerifyUserFound(user.Email.Value);
        VerifyPasswordValidated(command.Password, user.Password);
        VerifyTokenGenerated(user.Id, user.Email.Value, user.Role);
        response.Should().NotBeNull();
        response.Token.Should().Be(token);
        response.PhotoUrl.Should().Be(user.PhotoUrl);
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_NonExistingUser_When_HandlerExecuted_Then_ThrowsUserInvalidCredentailsException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.UserInvalidCredentails);
        var handler = new LoginHandler(_userRepositoryMock.Object, _passwordManagerMock.Object, _tokenGeneratorMock.Object, localizer);

        var command = LoginCommandMother.Valid();

        SetupUserNotFound(command.Email);

        var act = async () => await handler.Handle(command, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<UserInvalidCredentailsException>(because: "non-existing user should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyPasswordNotValidated();
        VerifyTokenNotGenerated();
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_UserWithWrongPassword_When_HandlerExecuted_Then_ThrowsUserInvalidCredentailsException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.UserInvalidCredentails);
        var handler = new LoginHandler(_userRepositoryMock.Object, _passwordManagerMock.Object, _tokenGeneratorMock.Object, localizer);

        var user = UserMother.Valid();
        user.SetVerificationDate(DateTime.UtcNow);
        var command = LoginCommandMother.Valid(email: user.Email.Value, password: "wrong-password");

        SetupUserFound(user);
        SetupPasswordValidation(command.Password, user.Password, false);

        var act = async () => await handler.Handle(command, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<UserInvalidCredentailsException>(because: "wrong password should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyTokenNotGenerated();
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_UnverifiedUser_When_HandlerExecuted_Then_ThrowsUserRegistrationWasNotConfirmedException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.UserRegistrationWasNotConfirmed);
        var handler = new LoginHandler(_userRepositoryMock.Object, _passwordManagerMock.Object, _tokenGeneratorMock.Object, localizer);

        var user = UserMother.Valid();
        var command = LoginCommandMother.Valid(email: user.Email.Value);

        SetupUserFound(user);
        SetupPasswordValidation(command.Password, user.Password, true);

        var act = async () => await handler.Handle(command, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<UserRegistrationWasNotConfirmedException>(because: "unverified user should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyTokenNotGenerated();
    }

    private void SetupUserFound(User user) =>
        _userRepositoryMock.Setup(x => x.GetActiveByEmailAsync(user.Email.Value)).ReturnsAsync(user);

    private void SetupUserNotFound(string email) =>
        _userRepositoryMock.Setup(x => x.GetActiveByEmailAsync(email)).ReturnsAsync((User?)null);

    private void SetupPasswordValidation(string password, string storedHash, bool isValid) =>
        _passwordManagerMock.Setup(x => x.Validate(password, storedHash)).Returns(isValid);

    private void SetupTokenGeneration(Guid userId, string email, string role, TokenDto token) =>
        _tokenGeneratorMock.Setup(x => x.CreateToken(userId, email, role)).Returns(token);

    private void VerifyUserFound(string email) =>
        _userRepositoryMock.Verify(x => x.GetActiveByEmailAsync(email), Times.Once);

    private void VerifyPasswordValidated(string password, string hash) =>
        _passwordManagerMock.Verify(x => x.Validate(password, hash), Times.Once);

    private void VerifyPasswordNotValidated() =>
        _passwordManagerMock.Verify(x => x.Validate(It.IsAny<string>(), It.IsAny<string>()), Times.Never);

    private void VerifyTokenGenerated(Guid userId, string email, string role) =>
        _tokenGeneratorMock.Verify(x => x.CreateToken(userId, email, role), Times.Once);

    private void VerifyTokenNotGenerated() =>
        _tokenGeneratorMock.Verify(x => x.CreateToken(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
}