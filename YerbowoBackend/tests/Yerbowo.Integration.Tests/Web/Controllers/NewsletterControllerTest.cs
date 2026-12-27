namespace Yerbowo.Integration.Tests.Web.Controllers;

[Collection(IntegrationTestCollection.Name)]
public class NewsletterControllerTest(IntegrationTestFixture fixture) : ApiTestBase(fixture)
{
    [Fact]
    public async Task SavingChanges_Should_Insert_Outbox_Message_For_Domain_Event()
    {
        string email = $"outbox-{Guid.NewGuid()}@test.com";

        await InviteNewsletterAsync(email);

        var outboxMessages = await GetOutboxMessagesAsync();

        outboxMessages.Should().ContainSingle();

        var outboxMessage = outboxMessages.Single();

        outboxMessage.Type.Should().Be(nameof(NewsletterInvitedDomainEvent));
        outboxMessage.ProccessedAt.Should().BeNull();
        outboxMessage.Content.Should().Contain(email);
    }

    [Fact]
    public async Task Invite_Should_Refresh_Verification_Token_When_Newsletter_Already_Exists()
    {
        string email = $"invite-existing-{Guid.NewGuid()}@test.com";

        await InviteNewsletterAsync(email);

        string firstToken = (await GetNewsletterAsync(email)).VerificationToken;

        await InviteNewsletterAsync(email);

        string secondToken = (await GetNewsletterAsync(email)).VerificationToken;

        secondToken.Should().NotBe(firstToken);
        (await GetOutboxMessagesAsync()).Should().HaveCount(2);
    }

    [Fact]
    public async Task Subscribe_WithInvalidToken_Should_ReturnBadRequest()
    {
        string email = $"invalid-token-{Guid.NewGuid()}@test.com";

        await InviteNewsletterAsync(email);

        var newsletter = await GetNewsletterAsync(email);

        var command = new SubscribeNewsletterCommand(newsletter.Email, "invalid-token");

        var response = await Client.SendJsonAsync(
            HttpMethod.Post,
            "api/newsletter/subscribe",
            command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("invalid_token");
        (await IsNewsletterSubscribedAsync(email)).Should().BeFalse();
    }

    [Fact]
    public async Task Resubscribe_Should_Work()
    {
        string email = $"newsletter-{Guid.NewGuid()}@testemail.com";

        await RunNewsletterLifecycleAsync(email);
        await ProcessOutboxMessagesAsync();

        var firstOutboxMessages = await GetOutboxMessagesAsync();

        firstOutboxMessages.Should().HaveCount(2);
        firstOutboxMessages.Should().OnlyContain(message => message.ProccessedAt != null);
        EmailClient.SentEmails.Should().HaveCount(2);
        EmailClient.SentEmails.Should().OnlyContain(message => message.ToEmail == email);
        EmailClient.SentEmails.Select(message => message.TemplateId)
            .Should().BeEquivalentTo(new[]
            {
                "test-newsletter-invitation",
                "test-newsletter-coupon"
            });

        await RunNewsletterLifecycleAsync(email);
        await ProcessOutboxMessagesAsync();

        var secondOutboxMessages = await GetOutboxMessagesAsync();

        secondOutboxMessages.Should().HaveCount(4);
        secondOutboxMessages.Should().OnlyContain(message => message.ProccessedAt != null);
        EmailClient.SentEmails.Should().HaveCount(4);
        EmailClient.SentEmails.Should().OnlyContain(message => message.ToEmail == email);
    }

    [Fact]
    public async Task Invite_WhenAlreadySubscribed_Should_ReturnBadRequest()
    {
        string email = $"already-subscribed-{Guid.NewGuid()}@test.com";

        await InviteNewsletterAsync(email);

        var newsletter = await GetNewsletterAsync(email);

        await SubscribeNewsletterAsync(newsletter);

        var response = await Client.SendJsonAsync(
            HttpMethod.Post,
            "api/newsletter/invite",
            new InviteNewsletterCommand { Email = email });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("email_is_already_subscribed_to_newsletter");
    }

    [Fact]
    public async Task Subscribe_WhenAlreadySubscribed_Should_ReturnBadRequest()
    {
        string email = $"subscribe-twice-{Guid.NewGuid()}@test.com";

        await InviteNewsletterAsync(email);

        var newsletter = await GetNewsletterAsync(email);

        await SubscribeNewsletterAsync(newsletter);

        var response = await Client.SendJsonAsync(
            HttpMethod.Post,
            "api/newsletter/subscribe",
            new SubscribeNewsletterCommand(newsletter.Email, newsletter.VerificationToken));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("email_was_already_confirmed");
    }

    [Fact]
    public async Task Subscribe_WithMissingNewsletter_Should_ReturnBadRequest()
    {
        var command = new SubscribeNewsletterCommand(
            $"missing-newsletter-{Guid.NewGuid()}@test.com",
            "any-token");

        var response = await Client.SendJsonAsync(
            HttpMethod.Post,
            "api/newsletter/subscribe",
            command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("newsletter_not_found");
    }

    [Fact]
    public async Task Unsubscribe_WithInvalidToken_Should_ReturnBadRequest()
    {
        string email = $"unsubscribe-invalid-{Guid.NewGuid()}@test.com";

        await InviteNewsletterAsync(email);

        var newsletter = await GetNewsletterAsync(email);

        var response = await Client.SendJsonAsync(
            HttpMethod.Post,
            "api/newsletter/unsubscribe",
            new UnsubscribeNewsletterCommand(newsletter.Email, "invalid-token"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("invalid_token");
    }

    [Fact]
    public async Task Unsubscribe_WithMissingNewsletter_Should_ReturnBadRequest()
    {
        var command = new UnsubscribeNewsletterCommand(
            $"missing-unsubscribe-{Guid.NewGuid()}@test.com",
            "any-token");

        var response = await Client.SendJsonAsync(
            HttpMethod.Post,
            "api/newsletter/unsubscribe",
            command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var error = await response.ReadAsAsync<ApiError>();

        error.Code.Should().Be("newsletter_not_found");
    }

    private async Task RunNewsletterLifecycleAsync(string email)
    {
        await InviteNewsletterAsync(email);

        var newsletter = await GetNewsletterAsync(email);

        await SubscribeNewsletterAsync(newsletter);

        (await IsNewsletterSubscribedAsync(email)).Should().BeTrue();

        await UnsubscribeNewsletterAsync(newsletter);

        (await IsNewsletterSubscribedAsync(email)).Should().BeFalse();
    }

    private async Task ProcessOutboxMessagesAsync()
    {
        await using var scope = ScopeFactory.CreateAsyncScope();

        var logger = scope.ServiceProvider.GetRequiredService<ILogger<OutboxMessagesJob>>();
        var jsonOptions = scope.ServiceProvider.GetRequiredService<IInterfaceConverterJsonOptions>();

        var job = new OutboxMessagesJob(ScopeFactory, logger, jsonOptions, TimeProvider.System);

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

    private async Task<bool> IsNewsletterSubscribedAsync(string email)
        => (await GetNewsletterAsync(email)).IsSubscribed();

    private async Task<Newsletter> GetNewsletterAsync(string email)
    {
        await using var scope = ScopeFactory.CreateAsyncScope();

        var newsletterRepository = scope.ServiceProvider
            .GetRequiredService<INewsletterRepository>();

        return await newsletterRepository.GetAsync(email)
            ?? throw new InvalidOperationException($"Newsletter '{email}' was not found.");
    }

    private async Task InviteNewsletterAsync(string email)
    {
        var command = new InviteNewsletterCommand
        {
            Email = email
        };

        var response = await Client.PostAsync("api/newsletter/invite", command);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private async Task SubscribeNewsletterAsync(Newsletter newsletter)
    {
        var command = new SubscribeNewsletterCommand(
            newsletter.Email,
            newsletter.VerificationToken);

        var response = await Client.PostAsync("api/newsletter/subscribe", command);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private async Task UnsubscribeNewsletterAsync(Newsletter newsletter)
    {
        var command = new UnsubscribeNewsletterCommand(
            newsletter.Email,
            newsletter.VerificationToken);

        var response = await Client.PostAsync("api/newsletter/unsubscribe", command);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
