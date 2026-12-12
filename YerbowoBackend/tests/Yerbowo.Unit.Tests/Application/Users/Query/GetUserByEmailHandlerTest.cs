namespace Yerbowo.Unit.Tests.Application.Users.Query;

public class GetUserByEmailHandlerTest
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly GetUserByEmailHandler _handler;

    public GetUserByEmailHandlerTest()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _handler = new GetUserByEmailHandler(_userRepositoryMock.Object);
    }

    [Fact]
    public async Task Given_ExistingUser_When_GetByEmail_Then_ReturnsUserDetailsDto()
    {
        var email = "john.doe@example.com";
        var user = UserMother.Valid(email: email);

        SetupGetUser(email, user);

        var request = new GetUserByEmailQuery(email, user.Id);
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().NotBeNull();
        result!.Email.Should().Be("john.doe@example.com");
        result.FirstName.Should().Be("John");
        result.LastName.Should().Be("Doe");
        result.Role.Should().Be("user");

        VerifyGetUserCalledOnce(email);
    }

    [Fact]
    public async Task Given_NonExistingUser_When_GetByEmail_Then_ReturnsNull()
    {
        var email = "nonexistent@example.com";

        SetupGetUser(email, null);

        var request = new GetUserByEmailQuery(email, Guid.NewGuid());
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().BeNull();

        VerifyGetUserCalledOnce(email);
    }

    [Fact]
    public async Task Given_UserBelongingToAnotherUser_When_GetByEmail_Then_ReturnsNull()
    {
        var email = "john.doe@example.com";
        var user = UserMother.Valid(email: email);

        SetupGetUser(email, user);

        var request = new GetUserByEmailQuery(email, Guid.NewGuid());
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().BeNull(because: "user belonging to another user must not be exposed");

        VerifyGetUserCalledOnce(email);
    }

    private void SetupGetUser(string email, User? user) =>
        _userRepositoryMock.Setup(x => x.GetActiveByEmailAsync(email)).ReturnsAsync(user);

    private void VerifyGetUserCalledOnce(string email) =>
        _userRepositoryMock.Verify(x => x.GetActiveByEmailAsync(email), Times.Once);
}