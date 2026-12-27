namespace Yerbowo.Infrastructure.BackgroundJobs;

internal sealed class OutboxMessagesJob(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxMessagesJob> logger,
    IInterfaceConverterJsonOptions interfaceConverterJsonOptions,
    TimeProvider timeProvider) : BackgroundService
{
    private static readonly TimeSpan PollingInterval = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan MaxPollingDelay = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan RetryBaseDelay = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan RetryMaxDelay = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan PublishAttemptTimeout = TimeSpan.FromSeconds(30);
    private const int BatchSize = 20;
    private const int MaxMessageAttempts = 3;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Process: Outbox messages.");

        int consecutiveFailures = 0;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessOutboxMessages(stoppingToken);
                consecutiveFailures = 0;
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                logger.LogInformation("OutboxMessagesJob cancelled.");
                break;
            }
            catch (Exception ex)
            {
                consecutiveFailures++;
                logger.LogError(
                    ex,
                    "Error while processing outbox messages. Consecutive failures: {FailureCount}.",
                    consecutiveFailures);
            }

            TimeSpan delay = consecutiveFailures == 0
                ? PollingInterval
                : BackgroundJobBackoff.GetDelay(consecutiveFailures, PollingInterval, MaxPollingDelay);

            try
            {
                await Task.Delay(delay, timeProvider, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                logger.LogInformation("OutboxMessagesJob cancelled.");
                break;
            }
        }
    }

    internal bool HasExecutionTask => ExecuteTask is not null;

    internal bool IsExecutionTaskCompletedSuccessfully
        => ExecuteTask is { IsCompletedSuccessfully: true };

    internal async Task ProcessOutboxMessages(CancellationToken cancellationToken)
    {
        List<Guid> messageIds = await GetPendingMessageIdsAsync(cancellationToken);

        foreach (Guid messageId in messageIds)
        {
            await ProcessMessageAsync(messageId, cancellationToken);
        }
    }

    private async Task<List<Guid>> GetPendingMessageIdsAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<YerbowoContext>();

        return await dbContext
            .Set<OutboxMessage>()
            .AsNoTracking()
            .Where(m => m.ProccessedAt == null)
            .OrderBy(m => m.CreatedAt)
            .ThenBy(m => m.Id)
            .Select(m => m.Id)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);
    }

    private async Task ProcessMessageAsync(Guid messageId, CancellationToken cancellationToken)
    {
        IDomainEvent domainEvent = await DeserializeMessageAsync(messageId, cancellationToken);

        if (domainEvent is null)
        {
            return;
        }

        for (int attempt = 1; ; attempt++)
        {
            Exception publishException = await TryPublishMessageAsync(messageId, domainEvent, cancellationToken);

            if (publishException is null)
            {
                return;
            }

            if (attempt < MaxMessageAttempts)
            {
                TimeSpan delay = BackgroundJobBackoff.GetDelay(attempt, RetryBaseDelay, RetryMaxDelay);
                logger.LogWarning(
                    publishException,
                    "Attempt {Attempt}/{MaxAttempts} to process outbox message {OutboxMessageId} failed. Retrying in {RetryDelay}.",
                    attempt,
                    MaxMessageAttempts,
                    messageId,
                    delay);

                await Task.Delay(delay, timeProvider, cancellationToken);
                continue;
            }

            logger.LogError(
                publishException,
                "Failed to process outbox message {OutboxMessageId} after {MaxAttempts} attempts. Marking it as failed.",
                messageId,
                MaxMessageAttempts);

            await MarkAsFailedAsync(messageId, publishException, cancellationToken);
            return;
        }
    }

    private async Task<Exception> TryPublishMessageAsync(
        Guid messageId,
        IDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<YerbowoContext>();
        var outboxMessage = await dbContext
            .Set<OutboxMessage>()
            .FirstOrDefaultAsync(m => m.Id == messageId && m.ProccessedAt == null, cancellationToken);

        if (outboxMessage is null)
        {
            return null;
        }

        var dispatcher = scope.ServiceProvider.GetRequiredService<IRequestDispatcher>();

        using var timeoutCts = new CancellationTokenSource(PublishAttemptTimeout, timeProvider);
        using var attemptCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

        try
        {
            await dispatcher.Publish(domainEvent, attemptCts.Token);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException ex) when (timeoutCts.IsCancellationRequested)
        {
            return new TimeoutException(
                $"Publishing outbox message {messageId} timed out after {PublishAttemptTimeout}.",
                ex);
        }
        catch (Exception ex)
        {
            return ex;
        }

        outboxMessage.ProccessedAt = timeProvider.GetUtcNow().UtcDateTime;
        outboxMessage.Error = null;
        await dbContext.SaveChangesAsync(cancellationToken);

        return null;
    }

    private async Task<IDomainEvent> DeserializeMessageAsync(Guid messageId, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<YerbowoContext>();
        var outboxMessage = await dbContext
            .Set<OutboxMessage>()
            .FirstOrDefaultAsync(m => m.Id == messageId && m.ProccessedAt == null, cancellationToken);

        if (outboxMessage is null)
        {
            return null;
        }

        IDomainEvent domainEvent;

        try
        {
            var jsonDeserializerOptions = interfaceConverterJsonOptions.GetJsonOptions(className: outboxMessage.Type);
            domainEvent = JsonSerializer.Deserialize<IDomainEvent>(outboxMessage.Content, jsonDeserializerOptions);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to deserialize outbox message {OutboxMessageId}.", messageId);
            MarkAsFailed(outboxMessage, ex);
            await dbContext.SaveChangesAsync(cancellationToken);
            return null;
        }

        if (domainEvent is not null)
        {
            return domainEvent;
        }

        logger.LogError(
            "Outbox message {OutboxMessageId} could not be deserialized. Marking it as failed.",
            messageId);

        outboxMessage.Error = "Unable to deserialize outbox message.";
        outboxMessage.ProccessedAt = timeProvider.GetUtcNow().UtcDateTime;
        await dbContext.SaveChangesAsync(cancellationToken);

        return null;
    }

    private async Task MarkAsFailedAsync(Guid messageId, Exception exception, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<YerbowoContext>();
        var outboxMessage = await dbContext
            .Set<OutboxMessage>()
            .FirstOrDefaultAsync(m => m.Id == messageId && m.ProccessedAt == null, cancellationToken);

        if (outboxMessage is null)
        {
            return;
        }

        MarkAsFailed(outboxMessage, exception);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private void MarkAsFailed(OutboxMessage outboxMessage, Exception exception)
    {
        outboxMessage.Error = exception.ToString();
        outboxMessage.ProccessedAt = timeProvider.GetUtcNow().UtcDateTime;
    }
}
