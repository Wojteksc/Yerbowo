namespace Yerbowo.Application.Functions.Users.Query.GetUserDetails;

public class GetUserByIdHandler(
	IUserRepository userRepository) : IQueryHandler<GetUserByIdQuery, UserDetailsDto?>
{
    public async Task<UserDetailsDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
	{
		var user = await userRepository.GetAsync(request.Id);

		if (user is null || user.Id != request.RequestingUserId)
			return null;

		return user.ToDetailsDto();
	}
}