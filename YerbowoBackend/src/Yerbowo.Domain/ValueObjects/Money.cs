namespace Yerbowo.Domain.ValueObjects;

public sealed record Money
{
    public const string DefaultCurrency = "PLN";

    public decimal Value { get; }
    public string Currency { get; }

    public Money(decimal value, string currency = DefaultCurrency)
    {
        if (value < 0)
            throw new ArgumentException("Money cannot be negative.", nameof(value));

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be empty.", nameof(currency));

        Value = Math.Round(value, 2, MidpointRounding.AwayFromZero);
        Currency = currency.ToUpperInvariant();
    }

    public static Money Zero => new(0);

    public static implicit operator Money(decimal value) => new(value);

    public static Money operator +(Money a, Money b) => Combine(a, b, a.Value + b.Value);
    public static Money operator -(Money a, Money b) => Combine(a, b, a.Value - b.Value);
    public static Money operator *(Money money, int quantity) => new(money.Value * quantity, money.Currency);
    public static Money operator *(int quantity, Money money) => money * quantity;
    public static bool operator <(Money a, Money b) => Compare(a, b) < 0;
    public static bool operator >(Money a, Money b) => Compare(a, b) > 0;
    public static bool operator <=(Money a, Money b) => Compare(a, b) <= 0;
    public static bool operator >=(Money a, Money b) => Compare(a, b) >= 0;

    public static Money Sum(IEnumerable<Money> values) =>
        values.Aggregate(Zero, (acc, x) => acc + x);

    private static Money Combine(Money a, Money b, decimal value)
    {
        AssertSameCurrency(a, b);
        return new Money(value, a.Currency);
    }

    private static int Compare(Money a, Money b)
    {
        AssertSameCurrency(a, b);
        return a.Value.CompareTo(b.Value);
    }

    private static void AssertSameCurrency(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new InvalidOperationException(
                $"Cannot combine {a.Currency} with {b.Currency}.");
    }

}