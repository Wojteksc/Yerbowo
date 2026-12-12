namespace Yerbowo.Unit.Tests.Common;

public static class UserMother
{
    public static User Valid(
        Guid? id = null,
        string firstName = "John",
        string lastName = "Doe",
        string email = "john.doe@example.com",
        string role = "user",
        string? companyName = "Test Corp",
        string? photoUrl = "http://example.com/photo.jpg",
        string? provider = "Facebook",
        string passwordHash = "hashedPassword",
        string verificationToken = "verification-token",
        DateTime? verifiedAt = null)
    {
        var user = new User(
            id ?? Guid.NewGuid(),
            firstName,
            lastName,
            new Email(email),
            role,
            companyName,
            photoUrl,
            provider);
        
        user.SetPassword(passwordHash);
        user.SetVerificationToken(verificationToken);
        
        if (verifiedAt.HasValue)
        {
            user.SetVerificationDate(verifiedAt.Value);
        }
        
        return user;
    }

    public static User Minimal(
        Guid? id = null,
        string firstName = "Min",
        string lastName = "User",
        string email = "min@example.com")
    {
        return Valid(id, firstName, lastName, email, companyName: null, photoUrl: null, provider: null);
    }

    public static User WithVerificationToken(
        string token,
        Guid? id = null)
    {
        return Valid(id: id, verificationToken: token);
    }

    public static User WithVerifiedEmail(
        DateTime? verifiedAt = null,
        Guid? id = null)
    {
        return Valid(id: id, verifiedAt: verifiedAt ?? DateTime.UtcNow);
    }

    public static User Removed(
        Guid? id = null)
    {
        var user = Valid(id: id);
        user.Remove();
        return user;
    }

    public static User WithCompany(
        string companyName = "Test Corp",
        Guid? id = null)
    {
        return Valid(id: id, companyName: companyName);
    }

    public static User WithPhotoUrl(
        string photoUrl = "http://example.com/photo.jpg",
        string provider = "Facebook",
        Guid? id = null)
    {
        return Valid(id: id, photoUrl: photoUrl, provider: provider);
    }
}

public static class SocialLoginCommandMother
{
    public static SocialLoginCommand Valid(
        string firstName = "John",
        string lastName = "Doe",
        string email = "john.doe@example.com",
        string photoUrl = "http://example.com/photo.jpg",
        string provider = "Facebook")
    {
        return new SocialLoginCommand
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PhotoUrl = photoUrl,
            Provider = provider
        };
    }

    public static SocialLoginCommand WithInvalidValue(
        string fieldName,
        string invalidValue)
    {
        var cmd = Valid();
        
        return fieldName switch
        {
            nameof(SocialLoginCommand.FirstName) => cmd with { FirstName = invalidValue },
            nameof(SocialLoginCommand.LastName) => cmd with { LastName = invalidValue },
            nameof(SocialLoginCommand.Email) => cmd with { Email = invalidValue },
            nameof(SocialLoginCommand.Provider) => cmd with { Provider = invalidValue },
            _ => throw new ArgumentException($"Unknown field: {fieldName}")
        };
    }
}

public static class RegisterCommandMother
{
    public static RegisterCommand Valid(
        string firstName = "John",
        string lastName = "Doe",
        string companyName = "Test Corp",
        string email = "john.doe@example.com",
        string password = "Password123")
    {
        return new RegisterCommand
        {
            FirstName = firstName,
            LastName = lastName,
            CompanyName = companyName,
            Email = email,
            ConfirmEmail = email,
            Password = password,
            ConfirmPassword = password
        };
    }

    public static RegisterCommand Minimal(
        string firstName = "Min",
        string lastName = "User",
        string email = "min@example.com",
        string password = "Password123")
    {
        return new RegisterCommand
        {
            FirstName = firstName,
            LastName = lastName,
            CompanyName = null,
            Email = email,
            ConfirmEmail = email,
            Password = password,
            ConfirmPassword = password
        };
    }

    public static RegisterCommand WithInvalidValue(
        string fieldName,
        string invalidValue)
    {
        var cmd = Valid();
        
        return fieldName switch
        {
            nameof(RegisterCommand.FirstName) => cmd with { FirstName = invalidValue },
            nameof(RegisterCommand.LastName) => cmd with { LastName = invalidValue },
            nameof(RegisterCommand.Email) => cmd with { Email = invalidValue },
            nameof(RegisterCommand.ConfirmEmail) => cmd with { ConfirmEmail = invalidValue },
            nameof(RegisterCommand.Password) => cmd with { Password = invalidValue },
            nameof(RegisterCommand.ConfirmPassword) => cmd with { ConfirmPassword = invalidValue },
            _ => throw new ArgumentException($"Unknown field: {fieldName}")
        };
    }
    
    public static RegisterCommand WithMismatchedPasswords(
        string password = "Password123",
        string confirmPassword = "Different456")
    {
        return Valid(password: password) with { ConfirmPassword = confirmPassword };
    }
    
    public static RegisterCommand WithShortPassword(
        string password = "123")
    {
        return Valid(password: password) with { ConfirmPassword = password };
    }
}

public static class LoginCommandMother
{
    public static LoginCommand Valid(
        string email = "john.doe@example.com",
        string password = "Password123")
    {
        return new LoginCommand
        {
            Email = email,
            Password = password
        };
    }

    public static LoginCommand WithInvalidValue(
        string fieldName,
        string invalidValue)
    {
        var cmd = Valid();
        
        return fieldName switch
        {
            nameof(LoginCommand.Email) => cmd with { Email = invalidValue },
            nameof(LoginCommand.Password) => cmd with { Password = invalidValue },
            _ => throw new ArgumentException($"Unknown field: {fieldName}")
        };
    }
}

public static class ConfirmRegistrationEmailCommandMother
{
    public static ConfirmRegistrationEmailCommand Valid(
        string email = "john.doe@example.com",
        string token = "valid-token")
    {
        return new ConfirmRegistrationEmailCommand(email, token);
    }

}

public static class ChangeUserCommandMother
{
    public static ChangeUserCommand Valid(
        Guid? id = null,
        string firstName = "John",
        string lastName = "Doe",
        string companyName = "Test Corp",
        string email = "john.doe@example.com",
        string currentPassword = "password",
        string newPassword = "newPassword123",
        string confirmPassword = "newPassword123")
    {
        var userId = id ?? Guid.NewGuid();

        return new ChangeUserCommand
        {
            Id = userId,
            RequestingUserId = userId,
            FirstName = firstName,
            LastName = lastName,
            CompanyName = companyName,
            Email = email,
            ConfirmEmail = email,
            CurrentPassword = currentPassword,
            NewPassword = newPassword,
            ConfirmPassword = confirmPassword
        };
    }

    public static ChangeUserCommand WithoutPassword(
        Guid? id = null,
        string firstName = "John",
        string lastName = "Doe",
        string companyName = "Test Corp",
        string email = "john.doe@example.com",
        string currentPassword = "password")
    {
        var userId = id ?? Guid.NewGuid();

        return new ChangeUserCommand
        {
            Id = userId,
            RequestingUserId = userId,
            FirstName = firstName,
            LastName = lastName,
            CompanyName = companyName,
            Email = email,
            ConfirmEmail = email,
            CurrentPassword = currentPassword,
            NewPassword = null,
            ConfirmPassword = null
        };
    }

    public static ChangeUserCommand WithInvalidValue(
        string fieldName,
        object invalidValue,
        Guid? id = null)
    {
        var cmd = Valid(id: id);
        
        return fieldName switch
        {
            nameof(ChangeUserCommand.FirstName) => cmd with { FirstName = (string)invalidValue },
            nameof(ChangeUserCommand.LastName) => cmd with { LastName = (string)invalidValue },
            nameof(ChangeUserCommand.Email) => cmd with { Email = (string)invalidValue, ConfirmEmail = (string)invalidValue },
            nameof(ChangeUserCommand.ConfirmEmail) => cmd with { ConfirmEmail = (string)invalidValue },
            nameof(ChangeUserCommand.CurrentPassword) => cmd with { CurrentPassword = (string)invalidValue },
            nameof(ChangeUserCommand.NewPassword) => cmd with { NewPassword = (string)invalidValue, ConfirmPassword = (string)invalidValue },
            nameof(ChangeUserCommand.ConfirmPassword) => cmd with { ConfirmPassword = (string)invalidValue },
            nameof(ChangeUserCommand.CompanyName) => cmd with { CompanyName = (string)invalidValue },
            _ => throw new ArgumentException($"Unknown field: {fieldName}")
        };
    }
}

public sealed record ValidatedAuthFieldCase(
    string FieldName,
    string InvalidValue,
    string Description)
{
    public static TheoryData<ValidatedAuthFieldCase> SocialLoginFields => new()
    {
        new(nameof(SocialLoginCommand.FirstName), "", "empty string"),
        new(nameof(SocialLoginCommand.FirstName), null!, "null"),

        new(nameof(SocialLoginCommand.LastName), "", "empty string"),
        new(nameof(SocialLoginCommand.LastName), null!, "null"),

        new(nameof(SocialLoginCommand.Email), "not-an-email", "invalid format"),
        new(nameof(SocialLoginCommand.Email), "user@", "invalid format"),
        new(nameof(SocialLoginCommand.Email), "@domain.com", "invalid format"),
    };

    public static TheoryData<ValidatedAuthFieldCase> RegisterFields => new()
    {
        new(nameof(RegisterCommand.FirstName), "", "empty string"),
        new(nameof(RegisterCommand.FirstName), null!, "null"),

        new(nameof(RegisterCommand.LastName), "", "empty string"),
        new(nameof(RegisterCommand.LastName), null!, "null"),

        new(nameof(RegisterCommand.Email), "", "empty string"),
        new(nameof(RegisterCommand.Email), null!, "null"),
        new(nameof(RegisterCommand.Email), "   ", "whitespace"),
        new(nameof(RegisterCommand.Email), "not-an-email", "invalid format"),
        new(nameof(RegisterCommand.Email), "user@", "invalid format"),
        new(nameof(RegisterCommand.Email), "@domain.com", "invalid format"),
    };

    public static TheoryData<ValidatedAuthFieldCase> ChangeUserFields => new()
    {
        new(nameof(ChangeUserCommand.FirstName), "", "empty string"),
        new(nameof(ChangeUserCommand.FirstName), null!, "null"),

        new(nameof(ChangeUserCommand.LastName), "", "empty string"),
        new(nameof(ChangeUserCommand.LastName), null!, "null"),

        new(nameof(ChangeUserCommand.Email), "", "empty string"),
        new(nameof(ChangeUserCommand.Email), null!, "null"),
        new(nameof(ChangeUserCommand.Email), "   ", "whitespace"),
        new(nameof(ChangeUserCommand.Email), "not-an-email", "invalid format"),
        new(nameof(ChangeUserCommand.Email), "user@", "invalid format"),
        new(nameof(ChangeUserCommand.Email), "@domain.com", "invalid format"),
    };
}