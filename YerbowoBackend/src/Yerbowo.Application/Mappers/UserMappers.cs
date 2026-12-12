namespace Yerbowo.Application.Mappers;

public static class UserMappers
{
    public static UserDetailsDto ToDetailsDto(this User user) => new()
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        CompanyName = user.CompanyName,
        Email = user.Email.Value,
        Role = user.Role
    };

    public static User ToEntity(this RegisterCommand command, Guid id, string passwordHash)
    {
        var user = new User(
            id,
            command.FirstName,
            command.LastName,
            command.Email,
            "user",
            command.CompanyName,
            null,
            null);
        user.SetPassword(passwordHash);
        return user;
    }

    public static User ToEntity(this SocialLoginCommand command, Guid id, string email, string role, string photoUrl, string provider) => new(
        id,
        command.FirstName,
        command.LastName,
        email,
        role,
        null,
        command.PhotoUrl,
        command.Provider);

    public static void UpdateFromCommand(this User user, ChangeUserCommand command)
    {
        user.Update(command.FirstName, command.LastName, command.CompanyName, command.Email);
    }
}