namespace Yerbowo.Unit.Tests.Application.Users.Command;

public class ChangeUserHandlerTest
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IPasswordManager> _passwordManagerMock;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly ChangeUserHandler _handler;

    public ChangeUserHandlerTest()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _passwordManagerMock = new Mock<IPasswordManager>();
        _localizer = StringLocalizerFactory.Create();
        _handler = new ChangeUserHandler(_userRepositoryMock.Object, _passwordManagerMock.Object, _localizer);
    }

    [Fact]
    public async Task Given_ExistingUser_When_ChangeWithNewPassword_Then_UpdatesUserAndPassword()
    {
        var user = UserMother.Valid();
        var request = ChangeUserCommandMother.Valid(id: user.Id);
        var originalPassword = user.Password;
        var newPasswordHash = "newhashedPassword";

        SetupGetUser(user);
        SetupPasswordValidation(request.CurrentPassword, originalPassword, true);
        SetupPasswordHashing(request.NewPassword, newPasswordHash);
        SetupUserUpdate(user);

        await _handler.Handle(request, CancellationToken.None);

        VerifyGetUserCalledOnce(user.Id);
        VerifyPasswordValidated(request.CurrentPassword, originalPassword);
        VerifyPasswordHashed(request.NewPassword, newPasswordHash);
        VerifyUserUpdated(user);
        
        user.FirstName.Should().Be(request.FirstName);
        user.LastName.Should().Be(request.LastName);
        user.CompanyName.Should().Be(request.CompanyName);
        user.Email.Value.Should().Be(request.Email);
        user.Password.Should().Be(newPasswordHash);
    }

    [Fact]
    public async Task Given_ExistingUser_When_ChangeWithoutNewPassword_Then_UpdatesUserButNotPassword()
    {
        var user = UserMother.Valid();
        var request = ChangeUserCommandMother.WithoutPassword(id: user.Id);
        var originalPassword = user.Password;

        SetupGetUser(user);
        SetupPasswordValidation(request.CurrentPassword, originalPassword, true);
        SetupUserUpdate(user);

        await _handler.Handle(request, CancellationToken.None);

        VerifyGetUserCalledOnce(user.Id);
        VerifyPasswordValidated(request.CurrentPassword, originalPassword);
        VerifyPasswordNotHashed();
        VerifyUserUpdated(user);
        
        user.FirstName.Should().Be(request.FirstName);
        user.LastName.Should().Be(request.LastName);
        user.CompanyName.Should().Be(request.CompanyName);
        user.Email.Value.Should().Be(request.Email);
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_NonExistingUser_When_ChangeUser_Then_ThrowsUserNotFoundException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.UserNotFound);
        var handler = new ChangeUserHandler(_userRepositoryMock.Object, _passwordManagerMock.Object, localizer);

        var request = ChangeUserCommandMother.Valid(id: Guid.NewGuid());

        SetupGetUserNotFound(request.Id);

        var act = async () => await handler.Handle(request, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<UserNotFoundException>(because: "non-existing user should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyUserNotUpdated();
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_UserBelongingToAnotherUser_When_ChangeUser_Then_ThrowsUserNotFoundException_AndDoesNotUpdate(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.UserNotFound);
        var handler = new ChangeUserHandler(_userRepositoryMock.Object, _passwordManagerMock.Object, localizer);

        var user = UserMother.Valid();
        var request = ChangeUserCommandMother.Valid(id: user.Id) with
        {
            RequestingUserId = Guid.NewGuid()
        };

        SetupGetUser(user);

        var act = async () => await handler.Handle(request, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<UserNotFoundException>(because: "user belonging to someone else should not be modifiable");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyUserNotUpdated();
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_InvalidCurrentPassword_When_ChangeUser_Then_ThrowsUserPasswordIsIncorrectException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.UserPasswordIsIncorrect);
        var handler = new ChangeUserHandler(_userRepositoryMock.Object, _passwordManagerMock.Object, localizer);

        var user = UserMother.Valid();
        var request = ChangeUserCommandMother.Valid(id: user.Id, currentPassword: "wrongPassword");

        SetupGetUser(user);
        SetupPasswordValidation(request.CurrentPassword, user.Password, false);

        var act = async () => await handler.Handle(request, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<UserPasswordIsIncorrectException>(because: "invalid password should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyUserNotUpdated();
    }

    [Theory]
    [MemberData(nameof(ValidatedAuthFieldCase.ChangeUserFields), MemberType = typeof(ValidatedAuthFieldCase))]
    public async Task Given_ExistingUser_When_InvalidField_Then_ThrowsArgumentException(ValidatedAuthFieldCase testCase)
    {
        var user = UserMother.Valid();
        var request = ChangeUserCommandMother.WithInvalidValue(testCase.FieldName, testCase.InvalidValue, user.Id);

        SetupGetUser(user);
        SetupPasswordValidation(request.CurrentPassword, user.Password, true);
        SetupPasswordHashing(request.ConfirmPassword, "hashedPassword");

        var act = async () => await _handler.Handle(request, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>(because: $"{testCase.FieldName} with {testCase.Description} should be rejected");
        VerifyUserNotUpdated();
    }

    private void SetupGetUser(User user) =>
        _userRepositoryMock.Setup(x => x.GetAsync(user.Id)).ReturnsAsync(user);

    private void SetupGetUserNotFound(Guid id) =>
        _userRepositoryMock.Setup(x => x.GetAsync(id)).ReturnsAsync((User?)null);

    private void SetupPasswordValidation(string currentPassword, string storedHash, bool isValid) =>
        _passwordManagerMock.Setup(x => x.Validate(currentPassword, storedHash)).Returns(isValid);

    private void SetupPasswordHashing(string newPassword, string hash) =>
        _passwordManagerMock.Setup(x => x.Secure(newPassword)).Returns(hash);

    private void SetupUserUpdate(User user) =>
        _userRepositoryMock.Setup(x => x.UpdateAsync(user)).Returns(Task.CompletedTask);

    private void VerifyGetUserCalledOnce(Guid id) =>
        _userRepositoryMock.Verify(x => x.GetAsync(id), Times.Once);

    private void VerifyGetUserNotCalled() =>
        _userRepositoryMock.Verify(x => x.GetAsync(It.IsAny<Guid>()), Times.Never);

    private void VerifyPasswordValidated(string currentPassword, string storedHash) =>
        _passwordManagerMock.Verify(x => x.Validate(currentPassword, storedHash), Times.Once);

    private void VerifyPasswordHashed(string newPassword, string hash) =>
        _passwordManagerMock.Verify(x => x.Secure(newPassword), Times.Once);

    private void VerifyPasswordNotHashed() =>
        _passwordManagerMock.Verify(x => x.Secure(It.IsAny<string>()), Times.Never);

    private void VerifyUserUpdated(User user) =>
        _userRepositoryMock.Verify(x => x.UpdateAsync(user), Times.Once);

    private void VerifyUserNotUpdated() =>
        _userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
}