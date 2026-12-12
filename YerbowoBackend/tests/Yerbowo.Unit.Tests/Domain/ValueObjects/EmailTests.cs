namespace Yerbowo.Unit.Tests.Domain.ValueObjects;

public class EmailTests
{
    [Fact]
    public void GivenValidEmail_WhenCreating_ThenEmailIsCreatedSuccessfully()
    {
        const string validEmail = "test@example.com";

        var email = new Email(validEmail);

        email.Should().NotBeNull();
        email.Value.Should().Be("test@example.com");
    }

    [Theory]
    [InlineData("TEST@EXAMPLE.COM")]
    [InlineData("Test@Example.Com")]
    [InlineData("  test@example.com  ")]
    [InlineData("\ttest@example.com\n")]
    public void GivenEmailWithDifferentCasingAndWhitespace_WhenCreating_ThenEmailIsNormalized(string input)
    {
        const string expected = "test@example.com";

        var email = new Email(input);

        email.Value.Should().Be(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void GivenEmptyOrWhitespaceEmail_WhenCreating_ThenThrowsArgumentException(string input)
    {
        var action = () => new Email(input);

        action.Should().Throw<ArgumentException>()
            .WithMessage("*cannot be empty*")
            .And.ParamName.Should().Be("value");
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("@example.com")]
    [InlineData("test@")]
    [InlineData("test.example.com")]
    [InlineData("test@.com")]
    [InlineData("test@exam ple.com")]
    public void GivenInvalidEmailFormat_WhenCreating_ThenThrowsArgumentException(string input)
    {
        var action = () => new Email(input);

        action.Should().Throw<ArgumentException>()
            .WithMessage("*invalid format*")
            .And.ParamName.Should().Be("value");
    }

    [Fact]
    public void GivenEmailLongerThan320Characters_WhenCreating_ThenThrowsArgumentException()
    {
        var longEmail = new string('a', 310) + "@example.com";

        var action = () => new Email(longEmail);

        action.Should().Throw<ArgumentException>()
            .WithMessage("*too long*")
            .And.ParamName.Should().Be("value");
    }

    [Fact]
    public void GivenTwoEmailsWithSameValue_WhenComparing_ThenTheyAreEqual()
    {
        var email1 = new Email("test@example.com");
        var email2 = new Email("TEST@EXAMPLE.COM");

        email1.Should().Be(email2);
        (email1 == email2).Should().BeTrue();
        email1.GetHashCode().Should().Be(email2.GetHashCode());
    }

    [Fact]
    public void GivenTwoEmailsWithDifferentValues_WhenComparing_ThenTheyAreNotEqual()
    {
        var email1 = new Email("test1@example.com");
        var email2 = new Email("test2@example.com");

        email1.Should().NotBe(email2);
        (email1 == email2).Should().BeFalse();
    }

    [Fact]
    public void GivenEmail_WhenImplicitlyConvertingToString_ThenReturnsValue()
    {
        var email = new Email("test@example.com");

        string result = email;

        result.Should().Be("test@example.com");
    }

    [Fact]
    public void GivenString_WhenImplicitlyConvertingToEmail_ThenCreatesEmail()
    {
        const string input = "test@example.com";

        Email email = input;

        email.Value.Should().Be("test@example.com");
    }

    [Fact]
    public void GivenEmail_WhenToString_ThenReturnsValue()
    {
        var email = new Email("test@example.com");

        var result = email.ToString();

        result.Should().Be("test@example.com");
    }
}