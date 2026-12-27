namespace Yerbowo.Integration.Tests.BackgroundJobs;

public class BackgroundJobBackoffTest
{
    [Theory]
    [InlineData(1, 0d, 8000)]
    [InlineData(1, 0.5d, 9000)]
    [InlineData(2, 0d, 16000)]
    [InlineData(2, 0.5d, 18000)]
    [InlineData(10, 0d, 48000)]
    [InlineData(10, 0.5d, 54000)]
    [InlineData(10, 0.999999d, 60000)]
    public void GetDelay_Should_ApplyExponentialBackoffAndJitterDownAtCap(
        int attempt,
        double randomValue,
        double expectedMilliseconds)
    {
        TimeSpan delay = BackgroundJobBackoff.GetDelay(
            attempt,
            baseDelay: TimeSpan.FromSeconds(10),
            maxDelay: TimeSpan.FromMinutes(1),
            randomValue);

        delay.TotalMilliseconds.Should().BeApproximately(expectedMilliseconds, 1);
        delay.Should().BeLessThanOrEqualTo(TimeSpan.FromMinutes(1));
    }

    [Theory]
    [InlineData(1, 8000, 10000)]
    [InlineData(2, 16000, 20000)]
    [InlineData(3, 32000, 40000)]
    [InlineData(10, 48000, 60000)]
    public void GetDelay_Should_StayWithinJitterBounds(
        int attempt,
        double minimumMilliseconds,
        double maximumMilliseconds)
    {
        TimeSpan delay = BackgroundJobBackoff.GetDelay(
            attempt,
            baseDelay: TimeSpan.FromSeconds(10),
            maxDelay: TimeSpan.FromMinutes(1));

        delay.TotalMilliseconds.Should().BeGreaterThanOrEqualTo(minimumMilliseconds);
        delay.TotalMilliseconds.Should().BeLessThan(maximumMilliseconds);
    }

    [Fact]
    public void GetDelay_Should_KeepJitterActiveAtMaxDelayCap()
    {
        TimeSpan minimumJitterDelay = BackgroundJobBackoff.GetDelay(
            attempt: 10,
            baseDelay: TimeSpan.FromSeconds(10),
            maxDelay: TimeSpan.FromMinutes(1),
            randomValue: 0d);
        TimeSpan maximumJitterDelay = BackgroundJobBackoff.GetDelay(
            attempt: 10,
            baseDelay: TimeSpan.FromSeconds(10),
            maxDelay: TimeSpan.FromMinutes(1),
            randomValue: 0.999999d);

        minimumJitterDelay.Should().Be(TimeSpan.FromSeconds(48));
        maximumJitterDelay.Should().BeLessThan(TimeSpan.FromMinutes(1));
        maximumJitterDelay.Should().BeGreaterThan(minimumJitterDelay);
    }

    [Fact]
    public void GetDelay_Should_Throw_WhenAttemptIsLessThanOne()
    {
        Action act = () => BackgroundJobBackoff.GetDelay(
            attempt: 0,
            baseDelay: TimeSpan.FromSeconds(1),
            maxDelay: TimeSpan.FromSeconds(10),
            randomValue: 0.5d);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData(-0.1d)]
    [InlineData(1d)]
    [InlineData(1.5d)]
    public void GetDelay_Should_Throw_WhenRandomValueIsOutOfRange(double randomValue)
    {
        Action act = () => BackgroundJobBackoff.GetDelay(
            attempt: 1,
            baseDelay: TimeSpan.FromSeconds(1),
            maxDelay: TimeSpan.FromSeconds(10),
            randomValue);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
