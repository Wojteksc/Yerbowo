namespace Yerbowo.Unit.Tests.Factories;

public class StringLocalizerFactoryTest
{
    [Theory]
    [InlineData("en-US", "Product not found")]
    [InlineData("pl-PL", "Nie znaleziono produktu")]
    public void Given_Culture_When_CreateForCulture_Then_ReturnsMessageInThatCulture(
        string culture,
        string expectedMessage)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);

        localizer[Localizations.ProductNotFound].Value.Should().Be(expectedMessage);
    }
}
