namespace BrigadeB9Proba.Tests;

// Check that French callers are greeted with "Bonjour" before 18:00 and "Bonsoir" from 18:00 local time.
public class FrenchGreetingTests
{
    [Fact]
    [Trait("ac", "AC-035-01")]
    public async Task French_greeting_says_bonsoir_from_six_pm()
    {
        foreach (var (hour, query) in new[] { (18, "name=Anna&lang=fr"), (23, "name=Anna&lang=fr"), (20, "name=Anna&lang=FR") })
        {
            using var api = new GreetingApi(hour);

            Assert.Equal("Bonsoir, Anna!", await api.GetTextAsync(query));
        }

        using var beforeEvening = new GreetingApi(17);

        Assert.DoesNotContain("Bonsoir", await beforeEvening.GetTextAsync("name=Anna&lang=fr"));
    }

    [Fact]
    [Trait("ac", "AC-034-01")]
    public async Task French_greeting_says_bonjour_in_the_morning_and_during_the_day()
    {
        foreach (var (hour, query) in new[] { (8, "name=Anna&lang=fr"), (10, "name=Anna&lang=fr"), (17, "name=Anna&lang=fr"), (15, "name=Anna&lang=FR") })
        {
            using var api = new GreetingApi(hour);

            Assert.Equal("Bonjour, Anna!", await api.GetTextAsync(query));
        }
    }
}
