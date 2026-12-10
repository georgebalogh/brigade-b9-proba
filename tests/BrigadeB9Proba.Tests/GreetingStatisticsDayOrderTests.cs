using BrigadeB9Proba.Greetings;

namespace BrigadeB9Proba.Tests;

// Check that a greeting of an earlier day recorded late around midnight neither resets nor adds to today's count.
public class GreetingStatisticsDayOrderTests
{
    static readonly DateOnly Before = new(2026, 10, 17);
    static readonly DateOnly After = new(2026, 10, 18);

    [Fact]
    [Trait("ac", "AC-D-024")]
    public void A_greeting_of_an_earlier_day_does_not_change_todays_count()
    {
        var lateOld = new GreetingStatistics(new FixedTime());
        lateOld.Record(After, "en", "Anna");
        lateOld.Record(Before, "en", "Ben");
        lateOld.Record(After, "hu", null);
        var stats = lateOld.Snapshot();
        Assert.Equal(2, stats.Today);
        Assert.Equal(new Dictionary<string, long> { ["en"] = 2, ["hu"] = 1 }, stats.ByLanguage);
        Assert.Equal([new NameCount("Anna", 1), new NameCount("Ben", 1)], stats.TopNames);

        var interleaved = new GreetingStatistics(new FixedTime());
        interleaved.Record(Before, "en", null);
        interleaved.Record(After, "en", null);
        interleaved.Record(Before, "en", null);
        stats = interleaved.Snapshot();
        Assert.Equal(1, stats.Today);
        Assert.Equal(new Dictionary<string, long> { ["en"] = 3 }, stats.ByLanguage);

        var inOrder = new GreetingStatistics(new FixedTime());
        inOrder.Record(Before, "en", null);
        inOrder.Record(Before, "en", null);
        inOrder.Record(After, "de", null);
        stats = inOrder.Snapshot();
        Assert.Equal(1, stats.Today);
        Assert.Equal(new Dictionary<string, long> { ["en"] = 2, ["de"] = 1 }, stats.ByLanguage);
    }

    // Fix the clock just after midnight and the time zone to UTC so results are independent of the host.
    sealed class FixedTime : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 10, 18, 0, 0, 1, TimeSpan.Zero);

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }
}
