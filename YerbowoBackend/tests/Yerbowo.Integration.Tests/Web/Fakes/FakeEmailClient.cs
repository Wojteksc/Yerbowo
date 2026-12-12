namespace Yerbowo.Integration.Tests.Web.Fakes;

public sealed class FakeEmailClient : IEmailClient
{
    private readonly List<SentEmail> _sentEmails = [];
    private readonly object _lock = new();

    public IReadOnlyList<SentEmail> SentEmails
    {
        get
        {
            lock (_lock)
            {
                return _sentEmails.ToArray();
            }
        }
    }

    public Task SendAsync(string templateId, string toEmail, object dynamicTemplateData)
    {
        lock (_lock)
        {
            _sentEmails.Add(new SentEmail(templateId, toEmail, dynamicTemplateData));
        }

        return Task.CompletedTask;
    }

    public sealed record SentEmail(string TemplateId, string ToEmail, object TemplateData);
}
