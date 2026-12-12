namespace Yerbowo.Unit.Tests.Application.Auth.Command;

public class ConfirmRegistrationEmailHandlerTest
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly ConfirmRegistrationEmailHandler _handler;

    public ConfirmRegistrationEmailHandlerTest()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _localizer = StringLocalizerFactory.Create();
        _handler = new ConfirmRegistrationEmailHandler(_userRepositoryMock.Object, _localizer);
    }

    [Fact]
    public async Task Given_ValidTokenForUnverifiedUser_When_HandlerExecuted_Then_ConfirmsEmailAndUpdatesUser()
    {
        var user = UserMother.WithVerificationToken("valid-token");
        var command = ConfirmRegistrationEmailCommandMother.Valid(email: user.Email.Value, token: "valid-token");

        SetupUserFound(user);

        await _handler.Handle(command, CancellationToken.None);

        VerifyUserFound(user.Email.Value);
        VerifyUserUpdated(user);
        user.VerifiedAt.Should().NotBeNull(because: "verified date should be set");
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_InvalidToken_When_HandlerExecuted_Then_ThrowsInvalidTokenException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.InvalidToken);
        var handler = new ConfirmRegistrationEmailHandler(_userRepositoryMock.Object, localizer);

        var user = UserMother.WithVerificationToken("different-token");
        var command = ConfirmRegistrationEmailCommandMother.Valid(email: user.Email.Value, token: "wrong-token");

        SetupUserFound(user);

        var act = async () => await handler.Handle(command, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<InvalidTokenException>(because: "invalid token should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyUserNotUpdated();
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_NonExistingUser_When_HandlerExecuted_Then_ThrowsUserNotFoundException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.UserNotFound);
        var handler = new ConfirmRegistrationEmailHandler(_userRepositoryMock.Object, localizer);

        var command = ConfirmRegistrationEmailCommandMother.Valid();

        SetupUserNotFound(command.Email);

        var act = async () => await handler.Handle(command, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<UserNotFoundException>(because: "non-existing user should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyUserNotUpdated();
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_AlreadyVerifiedUser_When_HandlerExecuted_Then_ThrowsEmailWasAlreadyConfirmedException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.EmailWasAlreadyConfirmed);
        var handler = new ConfirmRegistrationEmailHandler(_userRepositoryMock.Object, localizer);

        var user = UserMother.WithVerifiedEmail();
        user.SetVerificationToken("valid-token");
        var command = ConfirmRegistrationEmailCommandMother.Valid(email: user.Email.Value, token: "valid-token");

        SetupUserFound(user);

        var act = async () => await handler.Handle(command, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<EmailWasAlreadyConfirmedException>(because: "already verified user should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyUserNotUpdated();
    }

    private void SetupUserFound(User user) =>
        _userRepositoryMock.Setup(x => x.GetActiveByEmailAsync(user.Email.Value)).ReturnsAsync(user);

    private void SetupUserNotFound(string email) =>
        _userRepositoryMock.Setup(x => x.GetActiveByEmailAsync(email)).ReturnsAsync((User?)null);

    private void VerifyUserFound(string email) =>
        _userRepositoryMock.Verify(x => x.GetActiveByEmailAsync(email), Times.Once);

    private void VerifyUserUpdated(User user) =>
        _userRepositoryMock.Verify(x => x.UpdateAsync(user), Times.Once);

    private void VerifyUserNotUpdated() =>
        _userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
}