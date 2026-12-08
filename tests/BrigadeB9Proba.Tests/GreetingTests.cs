using BrigadeB9Proba.Greetings;

namespace BrigadeB9Proba.Tests;

// Check the default name and the switch from the morning greeting at 10 a.m.
public class GreetingTests
{
    [Theory]
    [InlineData(8, "Anna", "Good morning, Anna!")]
    [InlineData(15, "  Ben ", "Hello, Ben!")]
    [InlineData(15, null, "Hello, world!")]
    public void The_greeting_depends_on_the_time_of_day(int hour, string? name, string expected) =>
        Assert.Equal(expected, new GreetingService(new FixedTime(hour)).For(name).Text);

    // Fix the time zone to UTC so results are independent of the host.
    sealed class FixedTime(int hour) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 10, 17, hour, 0, 0, TimeSpan.Zero);

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }
}
