using System.Text.Json;

namespace Yerbowo.Unit.Tests.Application.Emails.Command;

public class SendRegistrationConfirmationEmailHandlerTest
{
    private const string BaseUrl = "http://localhost:5000";
    private readonly Mock<IEmailService<RegistrationConfirmationTemplate>> _emailServiceMock;
    private readonly SendRegistrationConfirmationEmailHandler _handler;
    private (string To, object Data)? _sentEmail;

    public SendRegistrationConfirmationEmailHandlerTest()
    {
        _emailServiceMock = new Mock<IEmailService<RegistrationConfirmationTemplate>>();
        IAppSettings appSettings = new TestAppSettings { BaseUrl = BaseUrl };
        _handler = new SendRegistrationConfirmationEmailHandler(_emailServiceMock.Object, appSettings);
    }

    [Fact]
    public async Task Given_ValidCommand_When_HandlerExecuted_Then_SendsEmailWithConfirmationLink()
    {
        var request = SendRegistrationConfirmationEmailCommandMother.Valid();

        SetupEmailService();

        await _handler.Handle(request, CancellationToken.None);

        _sentEmail.Should().NotBeNull(because: "email should be sent");
        _sentEmail!.Value.To.Should().Be(request.Email, because: "email should be sent to the recipient");

        var templateData = JsonSerializer.SerializeToElement(_sentEmail.Value.Data);
        templateData.GetProperty("RecipientName").GetString().Should().Be(request.FirstName);
        templateData.GetProperty("ConfirmationLink").GetString().Should().Be(
            $"{BaseUrl}/auth/potwierdz-email?email={request.Email}&token={request.VerificationToken}");
    }

    private void SetupEmailService() =>
        _emailServiceMock
            .Setup(x => x.SendAsync(It.IsAny<string>(), It.IsAny<object>()))
            .Callback<string, object>((to, data) => _sentEmail = (to, data))
            .Returns(Task.CompletedTask);
}
