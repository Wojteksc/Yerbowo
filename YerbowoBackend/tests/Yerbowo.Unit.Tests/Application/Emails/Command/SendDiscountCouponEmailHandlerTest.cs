using System.Text.Json;

namespace Yerbowo.Unit.Tests.Application.Emails.Command;

public class SendDiscountCouponEmailHandlerTest
{
    private const string BaseUrl = "http://localhost:5000";
    private readonly Mock<IEmailService<NewsletterCouponTemplate>> _emailServiceMock;
    private readonly SendDiscountCouponEmailHandler _handler;
    private (string To, object Data, CancellationToken CancellationToken)? _sentEmail;

    public SendDiscountCouponEmailHandlerTest()
    {
        _emailServiceMock = new Mock<IEmailService<NewsletterCouponTemplate>>();
        IAppSettings appSettings = new TestAppSettings { BaseUrl = BaseUrl };
        _handler = new SendDiscountCouponEmailHandler(_emailServiceMock.Object, appSettings);
    }

    [Fact]
    public async Task Given_ValidCommand_When_HandlerExecuted_Then_SendsEmailWithUnsubscribeLink()
    {
        var request = SendDiscountCouponEmailCommandMother.Valid();

        SetupEmailService();

        using var cts = new CancellationTokenSource();

        await _handler.Handle(request, cts.Token);

        _sentEmail.Should().NotBeNull(because: "email should be sent");
        _sentEmail!.Value.To.Should().Be(request.Email, because: "email should be sent to the recipient");
        _sentEmail.Value.CancellationToken.Should().Be(cts.Token);

        var templateData = JsonSerializer.SerializeToElement(_sentEmail.Value.Data);
        templateData.GetProperty("UnsubscribeLink").GetString().Should().Be(
            $"{BaseUrl}/newsletter/unsubscribe?email={request.Email}&token={request.VerificationToken}");
    }

    private void SetupEmailService() =>
        _emailServiceMock
            .Setup(x => x.SendAsync(It.IsAny<string>(), It.IsAny<object>(), It.IsAny<CancellationToken>()))
            .Callback<string, object, CancellationToken>((to, data, cancellationToken) =>
                _sentEmail = (to, data, cancellationToken))
            .Returns(Task.CompletedTask);
}
