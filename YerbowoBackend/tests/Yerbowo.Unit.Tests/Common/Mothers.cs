namespace Yerbowo.Unit.Tests.Common;

public static class MoneyMother
{
    public static Money PLN(decimal value) => new(value, "PLN");
    public static Money EUR(decimal value) => new(value, "EUR");
    public static Money USD(decimal value) => new(value, "USD");
    public static Money ZeroPLN() => Money.Zero;
    public static Money ZeroEUR() => new Money(0, "EUR");
}

public static class EmailMother
{
    public static Email Valid(string email = "test@example.com") => new(email);
    public static Email UpperCase(string email = "TEST@EXAMPLE.COM") => new(email);
    public static Email WithWhitespace(string email = "  test@example.com  ") => new(email);
}