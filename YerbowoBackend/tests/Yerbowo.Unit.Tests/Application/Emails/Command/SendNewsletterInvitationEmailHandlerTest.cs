using System.Text.Json;

namespace Yerbowo.Unit.Tests.Application.Emails.Command;

public class SendNewsletterInvitationEmailHandlerTest
{
    private const string BaseUrl = "http://localhost:5000";
    private readonly Mock<IEmailService<NewsletterInvitationTemplate>> _emailServiceMock;
    private readonly SendNewsletterInvitationEmailHandler _handler;
    private (string To, object Data, CancellationToken CancellationToken)? _sentEmail;

    public SendNewsletterInvitationEmailHandlerTest()
    {
        _emailServiceMock = new Mock<IEmailService<NewsletterInvitationTemplate>>();
        IAppSettings appSettings = new TestAppSettings { BaseUrl = BaseUrl };
        _handler = new SendNewsletterInvitationEmailHandler(_emailServiceMock.Object, appSettings);
    }

    [Fact]
    public async Task Given_ValidCommand_When_HandlerExecuted_Then_SendsEmailWithConfirmationLink()
    {
        var request = SendNewsletterInvitationEmailCommandMother.Valid();

        SetupEmailService();

        using var cts = new CancellationTokenSource();

        await _handler.Handle(request, cts.Token);

        _sentEmail.Should().NotBeNull(because: "email should be sent");
        _sentEmail!.Value.To.Should().Be(request.Email, because: "email should be sent to the recipient");
        _sentEmail.Value.CancellationToken.Should().Be(cts.Token);

        var templateData = JsonSerializer.SerializeToElement(_sentEmail.Value.Data);
        templateData.GetProperty("ConfirmationLink").GetString().Should().Be(
            $"{BaseUrl}/newsletter/subscribe?email={request.Email}&token={request.VerificationToken}");
    }

    private void SetupEmailService() =>
        _emailServiceMock
            .Setup(x => x.SendAsync(It.IsAny<string>(), It.IsAny<object>(), It.IsAny<CancellationToken>()))
            .Callback<string, object, CancellationToken>((to, data, cancellationToken) =>
                _sentEmail = (to, data, cancellationToken))
            .Returns(Task.CompletedTask);
}
