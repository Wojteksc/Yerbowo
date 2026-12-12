using System.ComponentModel.DataAnnotations;

namespace Yerbowo.Unit.Tests.Application.Validation;

public class CommandValidationTest
{
    [Theory]
    [MemberData(nameof(RegisterCommandCases))]
    public void Given_InvalidRegisterCommand_When_Validated_Then_ReturnsErrorForField(CommandValidationCase testCase) =>
        AssertValidationError(testCase);

    [Theory]
    [MemberData(nameof(LoginCommandCases))]
    public void Given_InvalidLoginCommand_When_Validated_Then_ReturnsErrorForField(CommandValidationCase testCase) =>
        AssertValidationError(testCase);

    [Theory]
    [MemberData(nameof(ChangeUserCommandCases))]
    public void Given_InvalidChangeUserCommand_When_Validated_Then_ReturnsErrorForField(CommandValidationCase testCase) =>
        AssertValidationError(testCase);

    [Theory]
    [MemberData(nameof(InviteNewsletterCommandCases))]
    public void Given_InvalidInviteNewsletterCommand_When_Validated_Then_ReturnsErrorForField(CommandValidationCase testCase) =>
        AssertValidationError(testCase);

    public static TheoryData<CommandValidationCase> RegisterCommandCases => new()
    {
        Case(RegisterCommandMother.WithInvalidValue(nameof(RegisterCommand.FirstName), ""), nameof(RegisterCommand.FirstName), "first name is required"),
        Case(RegisterCommandMother.WithInvalidValue(nameof(RegisterCommand.FirstName), null!), nameof(RegisterCommand.FirstName), "first name is required"),
        Case(RegisterCommandMother.WithInvalidValue(nameof(RegisterCommand.LastName), ""), nameof(RegisterCommand.LastName), "last name is required"),
        Case(RegisterCommandMother.WithInvalidValue(nameof(RegisterCommand.LastName), null!), nameof(RegisterCommand.LastName), "last name is required"),
        Case(RegisterCommandMother.WithInvalidValue(nameof(RegisterCommand.Email), ""), nameof(RegisterCommand.Email), "email is required"),
        Case(RegisterCommandMother.WithInvalidValue(nameof(RegisterCommand.Email), null!), nameof(RegisterCommand.Email), "email is required"),
        Case(RegisterCommandMother.WithInvalidValue(nameof(RegisterCommand.Email), "not-an-email"), nameof(RegisterCommand.Email), "email format is invalid"),
        Case(RegisterCommandMother.WithInvalidValue(nameof(RegisterCommand.ConfirmEmail), ""), nameof(RegisterCommand.ConfirmEmail), "confirm email is required"),
        Case(RegisterCommandMother.WithInvalidValue(nameof(RegisterCommand.ConfirmEmail), null!), nameof(RegisterCommand.ConfirmEmail), "confirm email is required"),
        Case(RegisterCommandMother.WithInvalidValue(nameof(RegisterCommand.ConfirmEmail), "not-an-email"), nameof(RegisterCommand.ConfirmEmail), "confirm email format is invalid"),

        Case(RegisterCommandMother.WithInvalidValue(nameof(RegisterCommand.Password), ""), nameof(RegisterCommand.Password), "password is required"),
        Case(RegisterCommandMother.WithInvalidValue(nameof(RegisterCommand.Password), null!), nameof(RegisterCommand.Password), "password is required"),
        Case(RegisterCommandMother.WithShortPassword(), nameof(RegisterCommand.Password), "password must have at least 6 characters"),
        Case(RegisterCommandMother.WithInvalidValue(nameof(RegisterCommand.ConfirmPassword), ""), nameof(RegisterCommand.ConfirmPassword), "confirm password is required"),
        Case(RegisterCommandMother.WithInvalidValue(nameof(RegisterCommand.ConfirmPassword), null!), nameof(RegisterCommand.ConfirmPassword), "confirm password is required"),
        Case(RegisterCommandMother.WithInvalidValue(nameof(RegisterCommand.ConfirmPassword), "123"), nameof(RegisterCommand.ConfirmPassword), "confirm password must have at least 6 characters"),
        Case(RegisterCommandMother.WithMismatchedPasswords(), nameof(RegisterCommand.ConfirmPassword), "passwords must match"),
    };

    public static TheoryData<CommandValidationCase> LoginCommandCases => new()
    {
        Case(LoginCommandMother.WithInvalidValue(nameof(LoginCommand.Email), ""), nameof(LoginCommand.Email), "email is required"),
        Case(LoginCommandMother.WithInvalidValue(nameof(LoginCommand.Email), null!), nameof(LoginCommand.Email), "email is required"),
        Case(LoginCommandMother.WithInvalidValue(nameof(LoginCommand.Email), "not-an-email"), nameof(LoginCommand.Email), "email format is invalid"),
        Case(LoginCommandMother.WithInvalidValue(nameof(LoginCommand.Password), ""), nameof(LoginCommand.Password), "password is required"),
        Case(LoginCommandMother.WithInvalidValue(nameof(LoginCommand.Password), null!), nameof(LoginCommand.Password), "password is required"),
    };

    public static TheoryData<CommandValidationCase> ChangeUserCommandCases => new()
    {
        Case(ChangeUserCommandMother.WithInvalidValue(nameof(ChangeUserCommand.FirstName), ""), nameof(ChangeUserCommand.FirstName), "first name is required"),
        Case(ChangeUserCommandMother.WithInvalidValue(nameof(ChangeUserCommand.FirstName), null!), nameof(ChangeUserCommand.FirstName), "first name is required"),
        Case(ChangeUserCommandMother.WithInvalidValue(nameof(ChangeUserCommand.LastName), ""), nameof(ChangeUserCommand.LastName), "last name is required"),
        Case(ChangeUserCommandMother.WithInvalidValue(nameof(ChangeUserCommand.LastName), null!), nameof(ChangeUserCommand.LastName), "last name is required"),
        Case(ChangeUserCommandMother.WithInvalidValue(nameof(ChangeUserCommand.Email), ""), nameof(ChangeUserCommand.Email), "email is required"),
        Case(ChangeUserCommandMother.WithInvalidValue(nameof(ChangeUserCommand.Email), null!), nameof(ChangeUserCommand.Email), "email is required"),
        Case(ChangeUserCommandMother.WithInvalidValue(nameof(ChangeUserCommand.Email), "not-an-email"), nameof(ChangeUserCommand.Email), "email format is invalid"),
        Case(ChangeUserCommandMother.WithInvalidValue(nameof(ChangeUserCommand.ConfirmEmail), ""), nameof(ChangeUserCommand.ConfirmEmail), "confirm email is required"),
        Case(ChangeUserCommandMother.WithInvalidValue(nameof(ChangeUserCommand.ConfirmEmail), null!), nameof(ChangeUserCommand.ConfirmEmail), "confirm email is required"),
        Case(ChangeUserCommandMother.WithInvalidValue(nameof(ChangeUserCommand.ConfirmEmail), "not-an-email"), nameof(ChangeUserCommand.ConfirmEmail), "confirm email format is invalid"),
        Case(ChangeUserCommandMother.Valid() with { ConfirmEmail = "other@example.com" }, nameof(ChangeUserCommand.ConfirmEmail), "emails must match"),
        Case(ChangeUserCommandMother.WithInvalidValue(nameof(ChangeUserCommand.CurrentPassword), ""), nameof(ChangeUserCommand.CurrentPassword), "current password is required"),
        Case(ChangeUserCommandMother.WithInvalidValue(nameof(ChangeUserCommand.CurrentPassword), null!), nameof(ChangeUserCommand.CurrentPassword), "current password is required"),
        Case(ChangeUserCommandMother.WithInvalidValue(nameof(ChangeUserCommand.CurrentPassword), "123"), nameof(ChangeUserCommand.CurrentPassword), "current password must have at least 6 characters"),
        Case(ChangeUserCommandMother.WithInvalidValue(nameof(ChangeUserCommand.NewPassword), "123"), nameof(ChangeUserCommand.NewPassword), "new password must have at least 6 characters"),
        Case(ChangeUserCommandMother.WithInvalidValue(nameof(ChangeUserCommand.ConfirmPassword), "123"), nameof(ChangeUserCommand.ConfirmPassword), "confirm password must have at least 6 characters"),
        Case(ChangeUserCommandMother.Valid() with { ConfirmPassword = "differentPassword" }, nameof(ChangeUserCommand.ConfirmPassword), "passwords must match"),
    };

    public static TheoryData<CommandValidationCase> InviteNewsletterCommandCases => new()
    {
        Case(InviteNewsletterCommandMother.Valid() with { Email = "not-an-email" }, nameof(InviteNewsletterCommand.Email), "email format is invalid"),
    };

    private static CommandValidationCase Case(object command, string fieldName, string because) =>
        new(fieldName, command, because);

    private static void AssertValidationError(CommandValidationCase testCase)
    {
        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(
            testCase.Command,
            new ValidationContext(testCase.Command),
            results,
            validateAllProperties: true);

        isValid.Should().BeFalse(because: testCase.Because);
        results.Should().Contain(
            result => result.MemberNames.Contains(testCase.FieldName),
            because: testCase.Because);
    }
}

public sealed record CommandValidationCase(string FieldName, object Command, string Because);
