namespace Yerbowo.Unit.Tests.Application.Auth.Command;


public class RegisterHandlerTest
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IWebEncoder> _webEncoderMock;
    private readonly Mock<IPasswordManager> _passwordManagerMock;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly RegisterHandler _handler;
    private User? _capturedUser;

    public RegisterHandlerTest()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _webEncoderMock = new Mock<IWebEncoder>();
        _passwordManagerMock = new Mock<IPasswordManager>();
        _localizer = StringLocalizerFactory.Create();
        _handler = new RegisterHandler(_userRepositoryMock.Object, _localizer, _webEncoderMock.Object, _passwordManagerMock.Object);
    }

    [Fact]
    public async Task Given_ValidCommand_When_HandlerExecuted_Then_CreatesUserWithCorrectData()
    {
        var command = RegisterCommandMother.Valid();
        var verificationToken = "verification-token";
        var passwordHash = "hashed-password";

        SetupEmailNotExists(command.Email);
        SetupWebEncoder(verificationToken);
        SetupPasswordHashing(command.Password, passwordHash);
        SetupUserCapture();

        await _handler.Handle(command, CancellationToken.None);

        _capturedUser.Should().NotBeNull(because: "user should be created");
        _capturedUser!.FirstName.Should().Be(command.FirstName, because: "first name should match command");
        _capturedUser.LastName.Should().Be(command.LastName, because: "last name should match command");
        _capturedUser.CompanyName.Should().Be(command.CompanyName, because: "company name should match command");
        _capturedUser.Email.Value.Should().Be(command.Email, because: "email should match command");
        _capturedUser.Role.Should().Be("user", because: "default role should be user");
        _capturedUser.Password.Should().Be(passwordHash, because: "password should be hashed");
        _capturedUser.VerificationToken.Should().Be(verificationToken, because: "verification token should be set");

        VerifyUserCreatedOnce();
    }

    [Fact]
    public async Task Given_ValidCommandWithoutCompanyName_When_HandlerExecuted_Then_CreatesUserWithNullCompanyName()
    {
        var command = RegisterCommandMother.Minimal();
        var verificationToken = "verification-token";
        var passwordHash = "hashed-password";

        SetupEmailNotExists(command.Email);
        SetupWebEncoder(verificationToken);
        SetupPasswordHashing(command.Password, passwordHash);
        SetupUserCapture();

        await _handler.Handle(command, CancellationToken.None);

        _capturedUser!.CompanyName.Should().BeNull(because: "company name should be null when not provided");
        VerifyUserCreatedOnce();
    }

    [Theory]
    [MemberData(nameof(ValidatedAuthFieldCase.RegisterFields), MemberType = typeof(ValidatedAuthFieldCase))]
    public async Task Given_InvalidField_When_HandlerExecuted_Then_ThrowsValidationException(ValidatedAuthFieldCase testCase)
    {
        var command = RegisterCommandMother.WithInvalidValue(testCase.FieldName, testCase.InvalidValue);

        SetupEmailNotExists();
        SetupWebEncoder("token");
        SetupPasswordHashing(command.Password, "hashed");

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>(because: $"{testCase.FieldName} with {testCase.Description} should be rejected");

        VerifyUserNotCreated();
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_ExistingEmail_When_HandlerExecuted_Then_ThrowsEmailIsAlreadyInUseException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.EmailIsAlreadyInUse);
        var handler = new RegisterHandler(_userRepositoryMock.Object, localizer, _webEncoderMock.Object, _passwordManagerMock.Object);

        var command = RegisterCommandMother.Valid();

        SetupEmailExists(command.Email);
        SetupWebEncoder("token");
        SetupPasswordHashing(command.Password, "hashed");

        var act = async () => await handler.Handle(command, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<EmailIsAlreadyInUseException>(because: "existing email should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyUserNotCreated();
    }

    private void SetupEmailNotExists(string email) =>
        _userRepositoryMock.Setup(x => x.ExistsByEmailAsync(email)).ReturnsAsync(false);

    private void SetupEmailNotExists() =>
        _userRepositoryMock.Setup(x => x.ExistsByEmailAsync(It.IsAny<Email>())).ReturnsAsync(false);

    private void SetupEmailExists(string email) =>
        _userRepositoryMock.Setup(x => x.ExistsByEmailAsync(email)).ReturnsAsync(true);

    private void SetupWebEncoder(string token) =>
        _webEncoderMock.Setup(x => x.Base64UrlEncodeGuid()).Returns(token);

    private void SetupPasswordHashing(string password, string hash) =>
        _passwordManagerMock.Setup(x => x.Secure(password)).Returns(hash);

    private void SetupUserCapture() =>
        _userRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<User>()))
            .Callback<User>(u => _capturedUser = u)
            .Returns(Task.CompletedTask);

    private void VerifyUserCreatedOnce() =>
        _userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Once);

    private void VerifyUserNotCreated() =>
        _userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);
}