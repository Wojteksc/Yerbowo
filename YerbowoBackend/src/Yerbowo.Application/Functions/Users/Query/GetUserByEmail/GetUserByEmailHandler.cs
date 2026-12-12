namespace Yerbowo.Application.Functions.Users.Query.GetUserByEmail;

public class GetUserByEmailHandler(
    IUserRepository userRepository) : IQueryHandler<GetUserByEmailQuery, UserDetailsDto?>
{
    public async Task<UserDetailsDto?> Handle(GetUserByEmailQuery request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetActiveByEmailAsync(request.Email);

        if (user is null || user.Id != request.RequestingUserId)
            return null;

        return user.ToDetailsDto();
    }
}