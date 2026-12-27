namespace Yerbowo.Integration.Tests.Web.Fakes;

public sealed class FakeEmailClient : IEmailClient
{
    private readonly List<SentEmail> _sentEmails = [];
    private readonly object _lock = new();
    private readonly TaskCompletionSource<bool> _firstSendAttempt =
        new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int _failuresRemaining;
    private int _hangsRemaining;
    private int _sendAttempts;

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

    public int SendAttempts
    {
        get
        {
            lock (_lock)
            {
                return _sendAttempts;
            }
        }
    }

    public void FailNextSends(int count)
    {
        lock (_lock)
        {
            _failuresRemaining = count;
        }
    }

    public void HangNextSends(int count)
    {
        lock (_lock)
        {
            _hangsRemaining = count;
        }
    }

    public Task WaitForFirstSendAttemptAsync()
    {
        lock (_lock)
        {
            return _sendAttempts > 0
                ? Task.CompletedTask
                : _firstSendAttempt.Task;
        }
    }

    public async Task SendAsync(
        string templateId,
        string toEmail,
        object dynamicTemplateData,
        CancellationToken cancellationToken = default)
    {
        bool shouldHang;

        lock (_lock)
        {
            _sendAttempts++;
            _firstSendAttempt.TrySetResult(true);

            if (_failuresRemaining > 0)
            {
                _failuresRemaining--;
                throw new InvalidOperationException("Simulated email sending failure.");
            }

            shouldHang = _hangsRemaining > 0;

            if (shouldHang)
            {
                _hangsRemaining--;
            }
            else
            {
                _sentEmails.Add(new SentEmail(templateId, toEmail, dynamicTemplateData));
            }
        }

        if (shouldHang)
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
        }
    }

    public sealed record SentEmail(string TemplateId, string ToEmail, object TemplateData);
}
