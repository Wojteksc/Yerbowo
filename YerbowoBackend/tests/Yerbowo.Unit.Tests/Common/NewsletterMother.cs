namespace Yerbowo.Unit.Tests.Common;

public static class NewsletterMother
{
    public static Newsletter Valid(
        Guid? id = null,
        string email = "test@test.com",
        string token = "verification-token")
    {
        var newsletter = Newsletter.Create(
            id ?? Guid.NewGuid(),
            email,
            token);
        return newsletter;
    }

    public static Newsletter Subscribed(
        Guid? id = null,
        string email = "test@test.com",
        string token = "verification-token")
    {
        var newsletter = Valid(id, email, token);
        newsletter.Subscribe();
        return newsletter;
    }
}

public static class SubscribeNewsletterCommandMother
{
    public static SubscribeNewsletterCommand Valid(
        string email = "test@test.com",
        string token = "verification-token")
    {
        return new SubscribeNewsletterCommand(email, token);
    }
}

public static class UnsubscribeNewsletterCommandMother
{
    public static UnsubscribeNewsletterCommand Valid(
        string email = "test@test.com",
        string token = "verification-token")
    {
        return new UnsubscribeNewsletterCommand(email, token);
    }
}

public static class InviteNewsletterCommandMother
{
    public static InviteNewsletterCommand Valid(
        string email = "test@test.com")
    {
        return new InviteNewsletterCommand { Email = email };
    }
}