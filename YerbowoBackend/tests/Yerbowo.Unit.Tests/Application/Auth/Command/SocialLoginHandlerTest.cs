namespace Yerbowo.Unit.Tests.Application.Auth.Command;

public class SocialLoginHandlerTest
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<ITokenGenerator> _tokenGeneratorMock;
    private readonly Mock<IIdGenerator> _idGeneratorMock;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly SocialLoginHandler _handler;

    public SocialLoginHandlerTest()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _tokenGeneratorMock = new Mock<ITokenGenerator>();
        _idGeneratorMock = new Mock<IIdGenerator>();
        _localizer = StringLocalizerFactory.Create();
        _handler = new SocialLoginHandler(_userRepositoryMock.Object, _tokenGeneratorMock.Object, _localizer, _idGeneratorMock.Object);
    }

    [Fact]
    public async Task Given_NewUserEmail_When_HandlerExecuted_Then_CreatesUserAndReturnsToken()
    {
        var userId = Guid.NewGuid();
        var command = SocialLoginCommandMother.Valid();
        var token = new TokenDto("test-token");

        SetupUserNotFound(command.Email);
        SetupTokenGeneration(userId, command.Email, "user");
        SetupIdGeneration(userId);
        SetupUserCreation();

        var response = await _handler.Handle(command, CancellationToken.None);

        VerifyUserCreated();
        VerifyUserNotUpdated();
        response.Should().NotBeNull(because: "should return response token");
        response.Token.Should().Be(token, because: "should return generated token");
    }

    [Fact]
    public async Task Given_ExistingUserWithoutPhotoUrl_When_HandlerExecuted_Then_UpdatesPhotoUrlAndReturnsToken()
    {
        var existingUser = UserMother.Valid();
        existingUser.SetPhotoUrl(null);
        var command = SocialLoginCommandMother.Valid(email: existingUser.Email.Value, photoUrl: "http://new-photo.com/photo.jpg");
        var token = new TokenDto("test-token");

        SetupUserFound(existingUser);
        SetupTokenGeneration(existingUser.Id, existingUser.Email.Value, existingUser.Role);

        var response = await _handler.Handle(command, CancellationToken.None);

        VerifyUserNotCreated();
        VerifyUserUpdated(existingUser);
        existingUser.PhotoUrl.Should().Be("http://new-photo.com/photo.jpg", because: "photo URL should be updated from command");
        response.Token.Should().NotBeNull(because: "should return token");
        response.PhotoUrl.Should().Be("http://new-photo.com/photo.jpg", because: "should return updated photo URL");
    }

    [Fact]
    public async Task Given_ExistingUserWithPhotoUrl_When_HandlerExecuted_Then_ReturnsTokenWithoutUpdatingPhotoUrl()
    {
        var existingUser = UserMother.Valid();
        var command = SocialLoginCommandMother.Valid(email: existingUser.Email.Value);
        var token = new TokenDto("test-token");

        SetupUserFound(existingUser);
        SetupTokenGeneration(existingUser.Id, existingUser.Email.Value, existingUser.Role);

        var response = await _handler.Handle(command, CancellationToken.None);

        VerifyUserNotCreated();
        VerifyUserNotUpdated();
        response.Token.Should().Be(token);
        response.PhotoUrl.Should().Be(existingUser.PhotoUrl);
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_EmailIsNull_When_HandlerExecuted_Then_ThrowsUserHasNoEmailException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = string.Format(ExpectedLocalizedMessage.For(culture, Localizations.UserHasNoEmail), "Facebook".ToTitle());
        var handler = new SocialLoginHandler(_userRepositoryMock.Object, _tokenGeneratorMock.Object, localizer, _idGeneratorMock.Object);

        var command = SocialLoginCommandMother.Valid() with { Email = null };

        var act = async () => await handler.Handle(command, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<UserHasNoEmailException>(because: "null email should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyUserNotCreated();
        VerifyUserNotUpdated();
    }

    [Theory]
    [MemberData(nameof(ValidatedAuthFieldCase.SocialLoginFields), MemberType = typeof(ValidatedAuthFieldCase))]
    public async Task Given_InvalidField_When_HandlerExecuted_Then_ThrowsArgumentException(ValidatedAuthFieldCase testCase)
    {
        var command = SocialLoginCommandMother.WithInvalidValue(testCase.FieldName, testCase.InvalidValue);
        SetupIdGeneration(Guid.NewGuid());

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>(because: $"{testCase.FieldName} with {testCase.Description} should be rejected");
        VerifyUserNotCreated();
        VerifyUserNotUpdated();
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_RemovedUser_When_HandlerExecuted_Then_ThrowsUserNotFoundException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.UserNotFound);
        var handler = new SocialLoginHandler(_userRepositoryMock.Object, _tokenGeneratorMock.Object, localizer, _idGeneratorMock.Object);

        var removedUser = UserMother.Removed();
        var command = SocialLoginCommandMother.Valid(email: removedUser.Email.Value);

        SetupUserFound(removedUser);

        var act = async () => await handler.Handle(command, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<UserNotFoundException>(because: "removed user should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyUserNotCreated();
        VerifyUserNotUpdated();
    }

    private void SetupUserNotFound(string email) =>
        _userRepositoryMock.Setup(x => x.GetByEmailAsync(email)).ReturnsAsync((User?)null);

    private void SetupUserFound(User user) =>
        _userRepositoryMock.Setup(x => x.GetByEmailAsync(user.Email.Value)).ReturnsAsync(user);

    private void SetupTokenGeneration(Guid userId, string email, string role) =>
        _tokenGeneratorMock.Setup(x => x.CreateToken(userId, email, role)).Returns(new TokenDto("test-token"));

    private void SetupIdGeneration(Guid userId) =>
        _idGeneratorMock.Setup(x => x.Generate()).Returns(userId);

    private void SetupUserCreation() =>
        _userRepositoryMock.Setup(x => x.AddAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

    private void VerifyUserCreated() =>
        _userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Once);

    private void VerifyUserNotCreated() =>
        _userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);

    private void VerifyUserUpdated(User user) =>
        _userRepositoryMock.Verify(x => x.UpdateAsync(user), Times.Once);

    private void VerifyUserNotUpdated() =>
        _userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
}