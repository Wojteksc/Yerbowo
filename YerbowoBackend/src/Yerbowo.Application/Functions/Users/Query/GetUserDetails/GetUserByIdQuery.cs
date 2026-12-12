namespace Yerbowo.Application.Functions.Users.Query.GetUserDetails;

public record GetUserByIdQuery(Guid Id, Guid RequestingUserId) : IQuery<UserDetailsDto?> { }