namespace Yerbowo.Infrastructure.Emails.Options;

[ExcludeFromCodeCoverage]
public record SendGridOptions
{
    public string ApiKey { get; init; }
    public Dictionary<string, string> TemplateIds { get; init; }
}