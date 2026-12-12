namespace BrigadeB9Proba.Tests;

// Check that Dutch callers are greeted with "Hoi" at any time of day.
public class DutchGreetingTests
{
    [Fact]
    [Trait("ac", "AC-044-01")]
    public async Task Dutch_greeting_says_hoi_at_any_time_of_day()
    {
        foreach (var (hour, query) in new[] { (8, "name=Anna&lang=nl"), (15, "name=Anna&lang=nl"), (20, "name=Anna&lang=nl"), (0, "name=Anna&lang=NL") })
        {
            using var api = new GreetingApi(hour);

            Assert.Equal("Hoi, Anna!", await api.GetTextAsync(query));
        }
    }
}
