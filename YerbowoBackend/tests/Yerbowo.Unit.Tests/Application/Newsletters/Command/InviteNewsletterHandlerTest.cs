namespace Yerbowo.Unit.Tests.Application.Newsletters.Command;

public class InviteNewsletterHandlerTest
{
    private readonly Mock<INewsletterRepository> _newsletterRepositoryMock;
    private readonly Mock<IWebEncoder> _webEncoderMock;
    private readonly Mock<IIdGenerator> _idGeneratorMock;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly InviteNewsletterHandler _handler;
    private Newsletter? _createdNewsletter;

    public InviteNewsletterHandlerTest()
    {
        _newsletterRepositoryMock = new Mock<INewsletterRepository>();
        _webEncoderMock = new Mock<IWebEncoder>();
        _idGeneratorMock = new Mock<IIdGenerator>();
        _localizer = StringLocalizerFactory.Create();
        _handler = new InviteNewsletterHandler(_newsletterRepositoryMock.Object, _localizer, _webEncoderMock.Object, _idGeneratorMock.Object);
    }

    [Fact]
    public async Task Given_NewEmail_When_Invite_Then_CreatesNewsletterAndReturnsResponse()
    {
        var email = "new@test.com";
        var token = "generated-token";
        var newsletterId = Guid.NewGuid();
        var request = InviteNewsletterCommandMother.Valid(email: email);

        SetupEmailNotExists(email);
        SetupIdGeneration(newsletterId);
        SetupWebEncoder(token);
        SetupNewsletterCreation();

        var response = await _handler.Handle(request, CancellationToken.None);

        VerifyEmailNotExists(email);
        VerifyIdGeneration();
        VerifyWebEncoderCalled();
        _createdNewsletter.Should().NotBeNull(because: "new newsletter should be created");
        _createdNewsletter!.Id.Should().Be(newsletterId);
        _createdNewsletter.Email.Value.Should().Be(email);
        _createdNewsletter.VerificationToken.Should().Be(token);
        _createdNewsletter.IsSubscribed().Should().BeFalse(because: "invitation does not subscribe the newsletter");
        VerifyNewsletterNotUpdated();
        response.Should().Be(_localizer[Localizations.NewsletterSentEmailResponse].Value);
    }

    [Fact]
    public async Task Given_ExistingUnsubscribedEmail_When_Invite_Then_UpdatesNewsletterWithNewToken()
    {
        var existingNewsletter = NewsletterMother.Valid(email: "existing@test.com", token: "old-token");
        var request = InviteNewsletterCommandMother.Valid(email: existingNewsletter.Email.Value);
        var newToken = "new-token";

        SetupEmailExists(request.Email, existingNewsletter);
        SetupWebEncoder(newToken);
        SetupNewsletterUpdate();

        var response = await _handler.Handle(request, CancellationToken.None);

        VerifyEmailExists(request.Email);
        VerifyWebEncoderCalled();
        VerifyNewsletterNotCreated();
        _newsletterRepositoryMock.Verify(x => x.UpdateAsync(existingNewsletter), Times.Once);
        existingNewsletter.VerificationToken.Should().Be(newToken);
        existingNewsletter.IsSubscribed().Should().BeFalse(because: "invitation does not subscribe the newsletter");
        response.Should().Be(_localizer[Localizations.NewsletterSentEmailResponse].Value);
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("pl-PL")]
    public async Task Given_AlreadySubscribedEmail_When_Invite_Then_ThrowsEmailIsAlreadySubscribedException_WithLocalizedMessage(string culture)
    {
        var localizer = StringLocalizerFactory.CreateForCulture(culture);
        var expectedMessage = ExpectedLocalizedMessage.For(culture, Localizations.EmailIsAlreadySubscribed);
        var handler = new InviteNewsletterHandler(_newsletterRepositoryMock.Object, localizer, _webEncoderMock.Object, _idGeneratorMock.Object);

        var email = "subscribed@test.com";
        var request = InviteNewsletterCommandMother.Valid(email: email);
        var existingNewsletter = NewsletterMother.Subscribed(email: email);

        SetupEmailExists(email, existingNewsletter);

        var act = async () => await handler.Handle(request, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<EmailIsAlreadySubscribedToNewsletterException>(because: "already subscribed email should throw");
        exception.Which.Message.Should().Be(expectedMessage, because: "message should be localized");
        VerifyNewsletterNotCreated();
        VerifyNewsletterNotUpdated();
    }

    private void SetupEmailNotExists(string email) =>
        _newsletterRepositoryMock.Setup(x => x.GetAsync(email)).ReturnsAsync((Newsletter?)null);

    private void SetupEmailExists(string email, Newsletter newsletter) =>
        _newsletterRepositoryMock.Setup(x => x.GetAsync(email)).ReturnsAsync(newsletter);

    private void SetupIdGeneration(Guid newsletterId) =>
        _idGeneratorMock.Setup(x => x.Generate()).Returns(newsletterId);

    private void SetupWebEncoder(string token) =>
        _webEncoderMock.Setup(x => x.Base64UrlEncodeGuid()).Returns(token);

    private void SetupNewsletterCreation() =>
        _newsletterRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Newsletter>()))
            .Callback<Newsletter>(newsletter => _createdNewsletter = newsletter)
            .Returns(Task.CompletedTask);

    private void SetupNewsletterUpdate() =>
        _newsletterRepositoryMock
            .Setup(x => x.UpdateAsync(It.IsAny<Newsletter>()))
            .Returns(Task.CompletedTask);

    private void VerifyEmailNotExists(string email) =>
        _newsletterRepositoryMock.Verify(x => x.GetAsync(email), Times.Once);

    private void VerifyEmailExists(string email) =>
        _newsletterRepositoryMock.Verify(x => x.GetAsync(email), Times.Once);

    private void VerifyIdGeneration() =>
        _idGeneratorMock.Verify(x => x.Generate(), Times.Once);

    private void VerifyWebEncoderCalled() =>
        _webEncoderMock.Verify(x => x.Base64UrlEncodeGuid(), Times.Once);

    private void VerifyNewsletterNotCreated() =>
        _newsletterRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Newsletter>()), Times.Never);

    private void VerifyNewsletterNotUpdated() =>
        _newsletterRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<Newsletter>()), Times.Never);
}
