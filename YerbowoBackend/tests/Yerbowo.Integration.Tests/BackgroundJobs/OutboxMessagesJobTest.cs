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

    private async Task SeedOutboxMessagesAsync(int count)
    {
        await using var scope = ScopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<YerbowoContext>();

        var messages = Enumerable.Range(0, count)
            .Select(index =>
            {
                string email = $"outbox-batch-{index}-{Guid.NewGuid()}@test.com";

                return new OutboxMessage
                {
                    Type = nameof(NewsletterInvitedDomainEvent),
                    Content = JsonSerializer.Serialize(
                        new NewsletterInvitedDomainEvent(email, $"token-{index}"))
                };
            })
            .ToList();

        await context.OutboxMessages.AddRangeAsync(messages);
        await context.SaveChangesAsync();
    }

    private async Task ProcessOutboxMessagesAsync()
    {
        await using var scope = ScopeFactory.CreateAsyncScope();

        var logger = scope.ServiceProvider.GetRequiredService<ILogger<OutboxMessagesJob>>();
        var jsonOptions = scope.ServiceProvider.GetRequiredService<IInterfaceConverterJsonOptions>();

        var job = new OutboxMessagesJob(ScopeFactory, logger, jsonOptions);

        await job.ProcessOutboxMessages(CancellationToken.None);
    }

    private async Task<IReadOnlyList<OutboxMessage>> GetOutboxMessagesAsync()
    {
        await using var scope = ScopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<YerbowoContext>();

        return await context.OutboxMessages
            .AsNoTracking()
            .ToListAsync();
    }
}
