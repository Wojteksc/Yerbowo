namespace Yerbowo.Unit.Tests.Common;

public static class SendRegistrationConfirmationEmailCommandMother
{
    public static SendRegistrationConfirmationEmailCommand Valid(
        string firstName = "John",
        string email = "john.doe@example.com",
        string verificationToken = "verification-token")
    {
        return new SendRegistrationConfirmationEmailCommand(firstName, email, verificationToken);
    }
}

public static class SendNewsletterInvitationEmailCommandMother
{
    public static SendNewsletterInvitationEmailCommand Valid(
        string email = "john.doe@example.com",
        string verificationToken = "verification-token")
    {
        return new SendNewsletterInvitationEmailCommand(email, verificationToken);
    }
}

public static class SendDiscountCouponEmailCommandMother
{
    public static SendDiscountCouponEmailCommand Valid(
        string email = "john.doe@example.com",
        string verificationToken = "verification-token")
    {
        return new SendDiscountCouponEmailCommand(email, verificationToken);
    }
}