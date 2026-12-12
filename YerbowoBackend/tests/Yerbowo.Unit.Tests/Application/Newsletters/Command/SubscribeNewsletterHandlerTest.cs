namespace Yerbowo.Unit.Tests.Application.Newsletters.Command;

public class SubscribeNewsletterHandlerTest
{
    private readonly Mock<INewsletterRepository> _newsletterRepositoryMock;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly SubscribeNewsletterHandler _handler;

    public SubscribeNewsletterHandlerTest()
    {
        _newsletterRepositoryMock = new Mock<INewsletterRepository>();
        _localizer = StringLocalizerFactory.Create();
        _handler = new SubscribeNewsletterHandler(_newsletterRepositoryMock.Object, _localizer);
    }

    [Fact]
    public async Task Given_ExistingNewsletterWithValidToken_When_Subscribe_Then_SubscribesNewsletter()
    {
        var newsletter = NewsletterMother.Valid();
        var request = SubscribeNewsletterCommandMother.Valid(email: newsletter.Email.Value, token: newsletter.VerificationToken);

        SetupGetNewsletter(newsletter);

        await _handler.Handle(request, CancellationToken.None);

        VerifyGetNewsletterCalledOnce(request.Email);
        VerifyNewsletterUpdated(newsletter);
        newsletter.VerifiedAt.Should().NotBeNull(because: "newsletter should be subscribed");
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_NonExistingNewsletter_When_Subscribe_Then_ThrowsNewsletterNotFoundException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.NewsletterNotFound);
        var handler = new SubscribeNewsletterHandler(_newsletterRepositoryMock.Object, localizer);

        var request = SubscribeNewsletterCommandMother.Valid(email: "nonexistent@test.com");

        SetupGetNewsletterNotFound(request.Email);

        var act = async () => await handler.Handle(request, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<NewsletterNotFoundException>(because: "non-existing newsletter should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyNewsletterNotUpdated();
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_InvalidToken_When_Subscribe_Then_ThrowsInvalidTokenException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.InvalidToken);
        var handler = new SubscribeNewsletterHandler(_newsletterRepositoryMock.Object, localizer);

        var newsletter = NewsletterMother.Valid();
        var request = SubscribeNewsletterCommandMother.Valid(email: newsletter.Email.Value, token: "wrong-token");

        SetupGetNewsletter(newsletter);

        var act = async () => await handler.Handle(request, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<InvalidTokenException>(because: "invalid token should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyNewsletterNotUpdated();
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_AlreadySubscribedNewsletter_When_Subscribe_Then_ThrowsEmailWasAlreadyConfirmedException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.EmailWasAlreadyConfirmed);
        var handler = new SubscribeNewsletterHandler(_newsletterRepositoryMock.Object, localizer);

        var newsletter = NewsletterMother.Subscribed();
        var request = SubscribeNewsletterCommandMother.Valid(email: newsletter.Email.Value, token: newsletter.VerificationToken);

        SetupGetNewsletter(newsletter);

        var act = async () => await handler.Handle(request, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<EmailWasAlreadyConfirmedException>(because: "already subscribed newsletter should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyNewsletterNotUpdated();
    }

    

    private void SetupGetNewsletter(Newsletter newsletter) =>
        _newsletterRepositoryMock.Setup(x => x.GetAsync(newsletter.Email.Value)).ReturnsAsync(newsletter);

    private void SetupGetNewsletterNotFound(string email) =>
        _newsletterRepositoryMock.Setup(x => x.GetAsync(email)).ReturnsAsync((Newsletter?)null);

    private void VerifyGetNewsletterCalledOnce(string email) =>
        _newsletterRepositoryMock.Verify(x => x.GetAsync(email), Times.Once);

    private void VerifyGetNewsletterNotFetched() =>
        _newsletterRepositoryMock.Verify(x => x.GetAsync(It.IsAny<string>()), Times.Never);

    private void VerifyNewsletterUpdated(Newsletter newsletter) =>
        _newsletterRepositoryMock.Verify(x => x.UpdateAsync(newsletter), Times.Once);

    private void VerifyNewsletterNotUpdated() =>
        _newsletterRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<Newsletter>()), Times.Never);

    private void VerifyNewsletterNotFound() =>
        _newsletterRepositoryMock.Verify(x => x.GetAsync(It.IsAny<Email>()), Times.Never);
}