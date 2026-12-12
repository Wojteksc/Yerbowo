namespace Yerbowo.Unit.Tests.Factories;

public sealed class TestAppSettings : IAppSettings
{
    public string BaseUrl { get; init; } = "http://localhost:5000";
}
