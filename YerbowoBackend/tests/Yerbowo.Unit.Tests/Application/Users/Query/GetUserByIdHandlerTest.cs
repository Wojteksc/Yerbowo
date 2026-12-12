namespace Yerbowo.Unit.Tests.Application.Users.Query;

public class GetUserByIdHandlerTest
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly GetUserByIdHandler _handler;

    public GetUserByIdHandlerTest()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _handler = new GetUserByIdHandler(_userRepositoryMock.Object);
    }

    [Fact]
    public async Task Given_ExistingUser_When_GetById_Then_ReturnsUserDetailsDto()
    {
        var userId = Guid.NewGuid();
        var user = UserMother.Valid(id: userId, firstName: "John", lastName: "Doe", email: "john.doe@example.com");

        SetupGetUser(userId, user);

        var request = new GetUserByIdQuery(userId, userId);
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().NotBeNull();
        result!.Id.Should().Be(userId);
        result.FirstName.Should().Be("John");
        result.LastName.Should().Be("Doe");
        result.Email.Should().Be("john.doe@example.com");
        result.Role.Should().Be("user");

        VerifyGetUserCalledOnce(userId);
    }

    [Fact]
    public async Task Given_NonExistingUser_When_GetById_Then_ReturnsNull()
    {
        var userId = Guid.NewGuid();

        SetupGetUser(userId, null);

        var request = new GetUserByIdQuery(userId, Guid.NewGuid());
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().BeNull();

        VerifyGetUserCalledOnce(userId);
    }

    [Fact]
    public async Task Given_UserBelongingToAnotherUser_When_GetById_Then_ReturnsNull()
    {
        var userId = Guid.NewGuid();
        var user = UserMother.Valid(id: userId);

        SetupGetUser(userId, user);

        var request = new GetUserByIdQuery(userId, Guid.NewGuid());
        var result = await _handler.Handle(request, CancellationToken.None);

        result.Should().BeNull(because: "user belonging to another user must not be exposed");

        VerifyGetUserCalledOnce(userId);
    }

    private void SetupGetUser(Guid userId, User? user) =>
        _userRepositoryMock.Setup(x => x.GetAsync(userId)).ReturnsAsync(user);

    private void VerifyGetUserCalledOnce(Guid userId) =>
        _userRepositoryMock.Verify(x => x.GetAsync(userId), Times.Once);
}