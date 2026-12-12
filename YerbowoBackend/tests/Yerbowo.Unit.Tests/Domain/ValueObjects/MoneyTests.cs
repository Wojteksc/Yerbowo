namespace Yerbowo.Unit.Tests.Domain.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void GivenPositiveValueAndDefaultCurrency_WhenCreating_ThenMoneyIsCreatedSuccessfully()
    {
        const decimal value = 100.50m;

        var money = new Money(value);

        money.Value.Should().Be(100.50m);
        money.Currency.Should().Be("PLN");
    }

    [Fact]
    public void GivenPositiveValueAndSpecificCurrency_WhenCreating_ThenMoneyIsCreatedWithCorrectCurrency()
    {
        const decimal value = 99.99m;
        const string currency = "EUR";

        var money = new Money(value, currency);

        money.Value.Should().Be(99.99m);
        money.Currency.Should().Be("EUR");
    }

    [Fact]
    public void GivenCurrencyInLowerCase_WhenCreating_ThenCurrencyIsNormalizedToUpperCase()
    {
        var money = new Money(10m, "eur");

        money.Currency.Should().Be("EUR");
    }

    [Fact]
    public void GivenCurrencyWithWhitespace_WhenCreating_ThenCurrencyIsUpperCasedButNotTrimmed()
    {
        var money = new Money(10m, "  usd  ");

        money.Currency.Should().Be("  USD  ");
    }

    [Fact]
    public void GivenValueWithMoreThanTwoDecimalPlaces_WhenCreating_ThenValueIsRoundedToTwoDecimalPlaces()
    {
        var money = new Money(10.005m);

        money.Value.Should().Be(10.01m);
    }

    [Fact]
    public void GivenValueWithTwoDecimalPlaces_WhenCreating_ThenValueIsPreserved()
    {
        var money = new Money(10.99m);

        money.Value.Should().Be(10.99m);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-1)]
    [InlineData(-100.50)]
    public void GivenNegativeValue_WhenCreating_ThenThrowsArgumentException(decimal value)
    {
        var action = () => new Money(value);

        action.Should().Throw<ArgumentException>()
            .WithMessage("*cannot be negative*")
            .And.ParamName.Should().Be("value");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void GivenEmptyOrWhitespaceCurrency_WhenCreating_ThenThrowsArgumentException(string currency)
    {
        var action = () => new Money(10m, currency);

        action.Should().Throw<ArgumentException>()
            .WithMessage("*cannot be empty*")
            .And.ParamName.Should().Be("currency");
    }

    [Fact]
    public void GivenZero_WhenAccessingZeroProperty_ThenReturnsZeroMoneyWithDefaultCurrency()
    {
        var zero = Money.Zero;

        zero.Value.Should().Be(0);
        zero.Currency.Should().Be("PLN");
    }

    [Fact]
    public void GivenTwoMoneyObjectsWithSameValueAndCurrency_WhenComparing_ThenTheyAreEqual()
    {
        var money1 = MoneyMother.PLN(100.50m);
        var money2 = MoneyMother.PLN(100.50m);

        money1.Should().Be(money2);
        (money1 == money2).Should().BeTrue();
        money1.GetHashCode().Should().Be(money2.GetHashCode());
    }

    [Fact]
    public void GivenTwoMoneyObjectsWithSameValueButDifferentCurrency_WhenComparing_ThenTheyAreNotEqual()
    {
        var money1 = MoneyMother.PLN(100m);
        var money2 = MoneyMother.EUR(100m);

        money1.Should().NotBe(money2);
        (money1 == money2).Should().BeFalse();
    }

    [Fact]
    public void GivenTwoMoneyObjectsWithDifferentValueButSameCurrency_WhenComparing_ThenTheyAreNotEqual()
    {
        var money1 = MoneyMother.PLN(100m);
        var money2 = MoneyMother.PLN(200m);

        money1.Should().NotBe(money2);
        (money1 == money2).Should().BeFalse();
    }

    [Fact]
    public void GivenMoneyAndDefault_WhenComparing_ThenTheyAreNotEqual()
    {
        var money = MoneyMother.PLN(100m);

        money.Should().NotBe(default(Money));
    }

    [Fact]
    public void GivenDecimal_WhenImplicitlyConvertingToMoney_ThenCreatesMoneyWithDefaultCurrency()
    {
        const decimal value = 123.45m;

        Money money = value;

        money.Value.Should().Be(123.45m);
        money.Currency.Should().Be("PLN");
    }

    [Fact]
    public void GivenMoney_WhenAccessingValueProperty_ThenReturnsDecimalValue()
    {
        var money = MoneyMother.PLN(123.45m);

        var value = money.Value;

        value.Should().Be(123.45m);
    }

    [Fact]
    public void GivenTwoMoneyObjectsWithSameCurrency_WhenAdding_ThenReturnsSumWithSameCurrency()
    {
        var money1 = MoneyMother.PLN(100.50m);
        var money2 = MoneyMother.PLN(50.25m);

        var result = money1 + money2;

        result.Value.Should().Be(150.75m);
        result.Currency.Should().Be("PLN");
    }

    [Fact]
    public void GivenTwoMoneyObjectsWithDifferentCurrency_WhenAdding_ThenThrowsInvalidOperationException()
    {
        var money1 = MoneyMother.PLN(100m);
        var money2 = MoneyMother.EUR(50m);

        var action = () => _ = money1 + money2;

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*Cannot combine PLN with EUR*");
    }

    [Fact]
    public void GivenMoneyAndZero_WhenAdding_ThenReturnsOriginalMoney()
    {
        var money = MoneyMother.PLN(100m);

        var result = money + Money.Zero;

        result.Should().Be(money);
    }

    [Fact]
    public void GivenTwoMoneyObjectsWithSameCurrency_WhenSubtracting_ThenReturnsDifferenceWithSameCurrency()
    {
        var money1 = MoneyMother.PLN(100m);
        var money2 = MoneyMother.PLN(30m);

        var result = money1 - money2;

        result.Value.Should().Be(70m);
        result.Currency.Should().Be("PLN");
    }

    [Fact]
    public void GivenTwoMoneyObjectsWithDifferentCurrency_WhenSubtracting_ThenThrowsInvalidOperationException()
    {
        var money1 = MoneyMother.PLN(100m);
        var money2 = MoneyMother.EUR(50m);

        var action = () => _ = money1 - money2;

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*Cannot combine PLN with EUR*");
    }

    [Fact]
    public void GivenMoneySubtractedFromItself_WhenSubtracting_ThenReturnsZero()
    {
        var money = MoneyMother.PLN(100m);

        var result = money - money;

        result.Value.Should().Be(0);
        result.Currency.Should().Be("PLN");
    }

    [Fact]
    public void GivenMoneyAndPositiveInteger_WhenMultiplying_ThenReturnsProductWithSameCurrency()
    {
        var money = MoneyMother.PLN(10.50m);
        const int quantity = 3;

        var result = money * quantity;

        result.Value.Should().Be(31.50m);
        result.Currency.Should().Be("PLN");
    }

    [Fact]
    public void GivenPositiveIntegerAndMoney_WhenMultiplying_ThenReturnsProductWithSameCurrency()
    {
        var money = MoneyMother.PLN(10.50m);
        const int quantity = 3;

        var result = quantity * money;

        result.Value.Should().Be(31.50m);
        result.Currency.Should().Be("PLN");
    }

    [Fact]
    public void GivenMoneyAndZero_WhenMultiplying_ThenReturnsZero()
    {
        var money = MoneyMother.PLN(100m);

        var result = money * 0;

        result.Value.Should().Be(0);
        result.Currency.Should().Be("PLN");
    }

    [Fact]
    public void GivenMoneyAndNegativeInteger_WhenMultiplying_ThenThrowsArgumentException()
    {
        var money = MoneyMother.PLN(10m);
        const int quantity = -3;

        var action = () => money * quantity;

        action.Should().Throw<ArgumentException>()
            .WithMessage("*cannot be negative*")
            .And.ParamName.Should().Be("value");
    }

    [Fact]
    public void GivenTwoMoneyObjectsWithSameCurrency_WhenComparingLessThan_ThenReturnsCorrectResult()
    {
        var money1 = MoneyMother.PLN(50m);
        var money2 = MoneyMother.PLN(100m);
        var money3 = MoneyMother.PLN(50m);

        (money1 < money2).Should().BeTrue();
        (money2 < money1).Should().BeFalse();
        (money1 < money3).Should().BeFalse();
    }

    [Fact]
    public void GivenTwoMoneyObjectsWithSameCurrency_WhenComparingGreaterThan_ThenReturnsCorrectResult()
    {
        var money1 = MoneyMother.PLN(100m);
        var money2 = MoneyMother.PLN(50m);
        var money3 = MoneyMother.PLN(100m);

        (money1 > money2).Should().BeTrue();
        (money2 > money1).Should().BeFalse();
        (money1 > money3).Should().BeFalse();
    }

    [Fact]
    public void GivenTwoMoneyObjectsWithSameCurrency_WhenComparingLessThanOrEqual_ThenReturnsCorrectResult()
    {
        var money1 = MoneyMother.PLN(50m);
        var money2 = MoneyMother.PLN(100m);
        var money3 = MoneyMother.PLN(50m);

        (money1 <= money2).Should().BeTrue();
        (money1 <= money3).Should().BeTrue();
        (money2 <= money1).Should().BeFalse();
    }

    [Fact]
    public void GivenTwoMoneyObjectsWithSameCurrency_WhenComparingGreaterThanOrEqual_ThenReturnsCorrectResult()
    {
        var money1 = MoneyMother.PLN(100m);
        var money2 = MoneyMother.PLN(50m);
        var money3 = MoneyMother.PLN(100m);

        (money1 >= money2).Should().BeTrue();
        (money1 >= money3).Should().BeTrue();
        (money2 >= money1).Should().BeFalse();
    }

    [Fact]
    public void GivenTwoMoneyObjectsWithDifferentCurrency_WhenComparing_ThenThrowsInvalidOperationException()
    {
        var money1 = MoneyMother.PLN(100m);
        var money2 = MoneyMother.EUR(50m);

        var action = () => _ = money1 < money2;

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*Cannot combine PLN with EUR*");
    }

    [Fact]
    public void GivenEmptyCollection_WhenSumming_ThenReturnsZero()
    {
        var empty = Enumerable.Empty<Money>();

        var result = Money.Sum(empty);

        result.Should().Be(Money.Zero);
    }

    [Fact]
    public void GivenSingleMoney_WhenSumming_ThenReturnsThatMoney()
    {
        var money = MoneyMother.PLN(100m);

        var result = Money.Sum(new[] { money });

        result.Should().Be(money);
    }

    [Fact]
    public void GivenMultipleMoneyObjectsWithSameCurrency_WhenSumming_ThenReturnsTotalSum()
    {
        var items = new[]
        {
            MoneyMother.PLN(10m),
            MoneyMother.PLN(20m),
            MoneyMother.PLN(30.50m)
        };

        var result = Money.Sum(items);

        result.Value.Should().Be(60.50m);
        result.Currency.Should().Be("PLN");
    }

    [Fact]
    public void GivenMoneyObjectsWithDifferentCurrency_WhenSumming_ThenThrowsInvalidOperationException()
    {
        var items = new[]
        {
            MoneyMother.PLN(100m),
            MoneyMother.EUR(50m)
        };

        var action = () => Money.Sum(items);

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*Cannot combine PLN with EUR*");
    }

    [Theory]
    [MemberData(nameof(RoundingCases))]
    public void GivenValueWithThreeDecimalPlaces_WhenCreating_ThenRoundsToTwoDecimalPlacesAwayFromZero(decimal input, decimal expected)
    {
        var money = new Money(input);

        money.Value.Should().Be(expected);
    }

    public static TheoryData<decimal, decimal> RoundingCases => new()
    {
        { 10.004m, 10.00m },
        { 10.005m, 10.01m },
        { 10.006m, 10.01m },
        { 10.995m, 11.00m },
        { 10.994m, 10.99m },
    };
}