namespace Yerbowo.Domain.ValueObjects;

public sealed record Email
{
    public string Value { get; }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Email cannot be empty.", nameof(value));

        value = value.Trim().ToLowerInvariant();

        if (!System.Net.Mail.MailAddress.TryCreate(value, out _))
            throw new ArgumentException("Email has invalid format.", nameof(value));

        if (value.Length > 320)
            throw new ArgumentException("Email is too long.", nameof(value));

        Value = value;
    }

    public static implicit operator Email(string value) => new(value);

    public static implicit operator string(Email email) => email.Value;

    public override string ToString() => Value;
}