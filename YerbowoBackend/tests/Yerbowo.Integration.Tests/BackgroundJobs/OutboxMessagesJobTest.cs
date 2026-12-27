namespace Yerbowo.Integration.Tests.BackgroundJobs;

[Collection(IntegrationTestCollection.Name)]
public class OutboxMessagesJobTest(IntegrationTestFixture fixture) : ApiTestBase(fixture)
{
    [Fact]
    public async Task ProcessOutboxMessages_Should_DoNothing_WhenThereAreNoMessages()
    {
        await ProcessOutboxMessagesAsync();

        EmailClient.SentEmails.Should().BeEmpty();
        (await GetOutboxMessagesAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task ProcessOutboxMessages_Should_ProcessOnlyOneBatch_AndContinueOnNextRun()
    {
        const int messagesCount = 25;
        const int batchSize = 20;

        await SeedOutboxMessagesAsync(messagesCount);

        await ProcessOutboxMessagesAsync();

        var afterFirstRun = await GetOutboxMessagesAsync();

        afterFirstRun.Should().HaveCount(messagesCount);
        afterFirstRun.Count(message => message.ProccessedAt != null).Should().Be(batchSize);
        EmailClient.SentEmails.Should().HaveCount(batchSize);

        await ProcessOutboxMessagesAsync();

        var afterSecondRun = await GetOutboxMessagesAsync();

        afterSecondRun.Should().OnlyContain(message => message.ProccessedAt != null);
        EmailClient.SentEmails.Should().HaveCount(messagesCount);
    }

    [Fact]
    public async Task ProcessOutboxMessages_Should_RetryTransientFailure_AndProcessMessage()
    {
        string email = $"outbox-retry-{Guid.NewGuid()}@test.com";
        await SeedOutboxMessagesAsync(email);
        EmailClient.FailNextSends(1);
        var timeProvider = new ManualTimeProvider();

        Task processingTask = ProcessOutboxMessagesAsync(timeProvider);
        await timeProvider.DriveUntilCompletedAsync(processingTask, TimeSpan.FromSeconds(5));

        EmailClient.SendAttempts.Should().Be(2);
        EmailClient.SentEmails.Should().ContainSingle()
            .Which.ToEmail.Should().Be(email);

        var message = (await GetOutboxMessagesAsync()).Should().ContainSingle().Subject;
        message.ProccessedAt.Should().NotBeNull();
        message.Error.Should().BeNull();
    }

    [Fact]
    public async Task ProcessOutboxMessages_Should_MarkFailedMessage_AndContinueWithNextMessages()
    {
        string failingEmail = $"outbox-failing-{Guid.NewGuid()}@test.com";
        string succeedingEmail = $"outbox-succeeding-{Guid.NewGuid()}@test.com";
        await SeedOutboxMessagesAsync(failingEmail, succeedingEmail);
        EmailClient.FailNextSends(3);
        var timeProvider = new ManualTimeProvider();

        Task processingTask = ProcessOutboxMessagesAsync(timeProvider);
        await timeProvider.DriveUntilCompletedAsync(processingTask, TimeSpan.FromSeconds(5));

        var messages = await GetOutboxMessagesAsync();
        messages.Should().HaveCount(2);
        messages.Should().OnlyContain(message => message.ProccessedAt != null);

        var failedMessage = messages.Single(message => message.Error != null);
        var succeededMessage = messages.Single(message => message.Error == null);

        failedMessage.Content.Should().Contain(failingEmail);
        failedMessage.Error.Should().Contain("Simulated email sending failure");
        succeededMessage.Content.Should().Contain(succeedingEmail);

        EmailClient.SendAttempts.Should().Be(4);
        EmailClient.SentEmails.Should().ContainSingle()
            .Which.ToEmail.Should().Be(succeedingEmail);

        await ProcessOutboxMessagesAsync();

        EmailClient.SendAttempts.Should().Be(4);
        EmailClient.SentEmails.Should().ContainSingle();
    }

    [Fact]
    public async Task ProcessOutboxMessages_Should_TimeoutPublishAttempt_AndRetryMessage()
    {
        string email = $"outbox-timeout-{Guid.NewGuid()}@test.com";
        await SeedOutboxMessagesAsync(email);
        EmailClient.HangNextSends(1);
        var timeProvider = new ManualTimeProvider();

        Task processingTask = ProcessOutboxMessagesAsync(timeProvider);

        TimeSpan publishTimeoutDelay = await timeProvider.WaitForNextTimerAsync(TimeSpan.FromSeconds(31));
        publishTimeoutDelay.Should().Be(TimeSpan.FromSeconds(30));

        await timeProvider.AdvanceNextTimerAsync(TimeSpan.FromSeconds(31));

        await timeProvider.DriveUntilCompletedAsync(processingTask, TimeSpan.FromSeconds(5));

        EmailClient.SendAttempts.Should().Be(2);
        EmailClient.SentEmails.Should().ContainSingle()
            .Which.ToEmail.Should().Be(email);

        var message = (await GetOutboxMessagesAsync()).Should().ContainSingle().Subject;
        message.ProccessedAt.Should().NotBeNull();
        message.Error.Should().BeNull();
    }

    [Fact]
    public async Task ProcessOutboxMessages_Should_MarkMalformedMessage_AndContinueWithNextMessages()
    {
        string validEmail = $"outbox-valid-{Guid.NewGuid()}@test.com";
        await SeedMalformedOutboxMessageAsync(DateTime.UtcNow.AddMinutes(-1));
        await SeedOutboxMessagesAsync(validEmail);

        await ProcessOutboxMessagesAsync();

        var messages = await GetOutboxMessagesAsync();
        messages.Should().HaveCount(2);
        messages.Should().OnlyContain(message => message.ProccessedAt != null);

        var malformedMessage = messages.Single(message => message.Content == "{ invalid json");
        var validMessage = messages.Single(message => message.Content != "{ invalid json");

        malformedMessage.Error.Should().NotBeNullOrWhiteSpace();
        validMessage.Error.Should().BeNull();

        EmailClient.SendAttempts.Should().Be(1);
        EmailClient.SentEmails.Should().ContainSingle()
            .Which.ToEmail.Should().Be(validEmail);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    public async Task ProcessOutboxMessages_Should_SkipMessage_WhenItWasAlreadyProcessedBeforeProcessing(
        int processedBeforeScope)
    {
        string email = $"outbox-raced-{Guid.NewGuid()}@test.com";
        await SeedOutboxMessagesAsync(email);

        var scopeFactory = new InterceptingScopeFactory(
            ScopeFactory,
            scopeNumber =>
            {
                if (scopeNumber == processedBeforeScope)
                {
                    MarkAllOutboxMessagesAsProcessed();
                }
            });

        await ProcessOutboxMessagesAsync(scopeFactory: scopeFactory);

        EmailClient.SendAttempts.Should().Be(0);
        var message = (await GetOutboxMessagesAsync()).Should().ContainSingle().Subject;
        message.ProccessedAt.Should().NotBeNull();
        message.Error.Should().BeNull();
    }

    [Fact]
    public async Task ProcessOutboxMessages_Should_StopWithoutMarkingFailed_WhenCancelledDuringRetryDelay()
    {
        string email = $"outbox-cancelled-delay-{Guid.NewGuid()}@test.com";
        await SeedOutboxMessagesAsync(email);
        EmailClient.FailNextSends(1);
        var timeProvider = new ManualTimeProvider();
        using var cts = new CancellationTokenSource();

        Task processingTask = ProcessOutboxMessagesAsync(
            timeProvider,
            cancellationToken: cts.Token);

        TimeSpan retryDelay = await timeProvider.WaitForNextTimerAsync(TimeSpan.FromSeconds(5));
        (retryDelay >= TimeSpan.FromSeconds(0.8) && retryDelay <= TimeSpan.FromSeconds(1))
            .Should().BeTrue();

        cts.Cancel();

        Func<Task> act = () => processingTask;
        await act.Should().ThrowAsync<OperationCanceledException>();

        EmailClient.SendAttempts.Should().Be(1);
        var message = (await GetOutboxMessagesAsync()).Should().ContainSingle().Subject;
        message.ProccessedAt.Should().BeNull();
        message.Error.Should().BeNull();
    }

    [Fact]
    public async Task ProcessOutboxMessages_Should_StopWithoutMarkingFailed_WhenCancelledDuringPublish()
    {
        string email = $"outbox-cancelled-publish-{Guid.NewGuid()}@test.com";
        await SeedOutboxMessagesAsync(email);
        EmailClient.HangNextSends(1);
        var timeProvider = new ManualTimeProvider();
        using var cts = new CancellationTokenSource();

        Task processingTask = ProcessOutboxMessagesAsync(
            timeProvider,
            cancellationToken: cts.Token);

        await EmailClient.WaitForFirstSendAttemptAsync();
        cts.Cancel();

        Func<Task> act = () => processingTask;
        await act.Should().ThrowAsync<OperationCanceledException>();

        EmailClient.SendAttempts.Should().Be(1);
        EmailClient.SentEmails.Should().BeEmpty();
        var message = (await GetOutboxMessagesAsync()).Should().ContainSingle().Subject;
        message.ProccessedAt.Should().BeNull();
        message.Error.Should().BeNull();
    }

    [Fact]
    public async Task ExecuteAsync_Should_RetryFailedBatchWithBackoff_AndResetAfterSuccess()
    {
        var scopeFactory = new FailingScopeFactory(ScopeFactory, failuresToSimulate: 2);
        var timeProvider = new ManualTimeProvider();
        OutboxMessagesJob job = CreateJob(scopeFactory, timeProvider);

        await job.StartAsync(CancellationToken.None);

        try
        {
            TimeSpan firstDelay = await timeProvider.AdvanceNextTimerAsync(TimeSpan.FromSeconds(61));
            TimeSpan secondDelay = await timeProvider.AdvanceNextTimerAsync(TimeSpan.FromSeconds(61));
            TimeSpan thirdDelay = await timeProvider.WaitForNextTimerAsync(TimeSpan.FromSeconds(61));

            (firstDelay >= TimeSpan.FromSeconds(8) && firstDelay <= TimeSpan.FromSeconds(10))
                .Should().BeTrue();
            (secondDelay >= TimeSpan.FromSeconds(16) && secondDelay <= TimeSpan.FromSeconds(20))
                .Should().BeTrue();
            thirdDelay.Should().Be(TimeSpan.FromSeconds(10));
            scopeFactory.Attempts.Should().Be(3);
        }
        finally
        {
            await job.StopAsync(CancellationToken.None);
        }

        job.HasExecutionTask.Should().BeTrue();
        job.IsExecutionTaskCompletedSuccessfully.Should().BeTrue();
    }

    [Fact]
    public async Task ExecuteAsync_Should_StopGracefully_WhenCancelledDuringFailureBackoff()
    {
        var scopeFactory = new FailingScopeFactory(ScopeFactory, failuresToSimulate: int.MaxValue);
        var timeProvider = new ManualTimeProvider();
        OutboxMessagesJob job = CreateJob(scopeFactory, timeProvider);

        await job.StartAsync(CancellationToken.None);

        TimeSpan delay = await timeProvider.WaitForNextTimerAsync(TimeSpan.FromSeconds(11));
        (delay >= TimeSpan.FromSeconds(8) && delay <= TimeSpan.FromSeconds(10))
            .Should().BeTrue();

        await job.StopAsync(CancellationToken.None);

        scopeFactory.Attempts.Should().Be(1);
        job.HasExecutionTask.Should().BeTrue();
        job.IsExecutionTaskCompletedSuccessfully.Should().BeTrue();
    }

    private async Task SeedOutboxMessagesAsync(int count)
    {
        string[] emails = Enumerable.Range(0, count)
            .Select(index => $"outbox-batch-{index}-{Guid.NewGuid()}@test.com")
            .ToArray();

        await SeedOutboxMessagesAsync(emails);
    }

    private async Task SeedOutboxMessagesAsync(params string[] emails)
    {
        await using var scope = ScopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<YerbowoContext>();
        var baseTime = DateTime.UtcNow;

        for (int index = 0; index < emails.Length; index++)
        {
            string email = emails[index];

            var message = new OutboxMessage
            {
                Type = nameof(NewsletterInvitedDomainEvent),
                Content = JsonSerializer.Serialize(
                    new NewsletterInvitedDomainEvent(email, $"token-{index}"))
            };

            context.OutboxMessages.Add(message);
            context.Entry(message).Property(nameof(BaseEntity.CreatedAt)).CurrentValue =
                baseTime.AddSeconds(index);
        }

        await context.SaveChangesAsync(isCurrentDate: false);
    }

    private async Task SeedMalformedOutboxMessageAsync(DateTime createdAt)
    {
        await using var scope = ScopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<YerbowoContext>();

        var message = new OutboxMessage
        {
            Type = nameof(NewsletterInvitedDomainEvent),
            Content = "{ invalid json"
        };

        context.OutboxMessages.Add(message);
        context.Entry(message).Property(nameof(BaseEntity.CreatedAt)).CurrentValue = createdAt;
        await context.SaveChangesAsync(isCurrentDate: false);
    }

    private async Task ProcessOutboxMessagesAsync(
        TimeProvider? timeProvider = null,
        IServiceScopeFactory? scopeFactory = null,
        CancellationToken cancellationToken = default)
    {
        await using var scope = ScopeFactory.CreateAsyncScope();

        var logger = scope.ServiceProvider.GetRequiredService<ILogger<OutboxMessagesJob>>();
        var jsonOptions = scope.ServiceProvider.GetRequiredService<IInterfaceConverterJsonOptions>();

        var job = new OutboxMessagesJob(
            scopeFactory ?? ScopeFactory,
            logger,
            jsonOptions,
            timeProvider ?? TimeProvider.System);

        await job.ProcessOutboxMessages(cancellationToken);
    }

    private OutboxMessagesJob CreateJob(IServiceScopeFactory scopeFactory, TimeProvider timeProvider)
    {
        using var scope = ScopeFactory.CreateScope();
        var jsonOptions = scope.ServiceProvider.GetRequiredService<IInterfaceConverterJsonOptions>();

        return new OutboxMessagesJob(
            scopeFactory,
            NullLogger<OutboxMessagesJob>.Instance,
            jsonOptions,
            timeProvider);
    }

    private void MarkAllOutboxMessagesAsProcessed()
    {
        using var scope = ScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<YerbowoContext>();

        foreach (OutboxMessage message in context.OutboxMessages.Where(m => m.ProccessedAt == null))
        {
            message.ProccessedAt = DateTime.UtcNow;
            message.Error = null;
        }

        context.SaveChanges();
    }

    private async Task<IReadOnlyList<OutboxMessage>> GetOutboxMessagesAsync()
    {
        await using var scope = ScopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<YerbowoContext>();

        return await context.OutboxMessages
            .AsNoTracking()
            .ToListAsync();
    }

    private sealed class FailingScopeFactory(
        IServiceScopeFactory innerScopeFactory,
        int failuresToSimulate) : IServiceScopeFactory
    {
        private int attempts;

        public int Attempts => Volatile.Read(ref attempts);

        public IServiceScope CreateScope()
        {
            if (Interlocked.Increment(ref attempts) <= failuresToSimulate)
            {
                throw new InvalidOperationException("Simulated outbox batch failure.");
            }

            return innerScopeFactory.CreateScope();
        }
    }

    private sealed class InterceptingScopeFactory(
        IServiceScopeFactory innerScopeFactory,
        Action<int> onScopeCreating) : IServiceScopeFactory
    {
        private int scopesCreated;

        public IServiceScope CreateScope()
        {
            int scopeNumber = Interlocked.Increment(ref scopesCreated);
            onScopeCreating(scopeNumber);
            return innerScopeFactory.CreateScope();
        }
    }
}
