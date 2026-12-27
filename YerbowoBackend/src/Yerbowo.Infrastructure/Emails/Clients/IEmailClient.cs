namespace Yerbowo.Infrastructure.Emails.Clients;

public interface IEmailClient
{
    Task SendAsync(
        string templateId,
        string toEmail,
        object dynamicTemplateData,
        CancellationToken cancellationToken = default);
}