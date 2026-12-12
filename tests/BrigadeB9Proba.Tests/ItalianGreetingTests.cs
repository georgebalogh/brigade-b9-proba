namespace BrigadeB9Proba.Tests;

// Check that Italian callers are greeted with "Buongiorno" before 18:00 and "Buonasera" from 18:00 local time.
public class ItalianGreetingTests
{
    [Fact]
    [Trait("ac", "AC-043-01")]
    public async Task Italian_greeting_says_buonasera_from_six_pm()
    {
        foreach (var (hour, query) in new[] { (18, "name=Anna&lang=it"), (23, "name=Anna&lang=it"), (20, "name=Anna&lang=IT") })
        {
            using var api = new GreetingApi(hour);

            Assert.Equal("Buonasera, Anna!", await api.GetTextAsync(query));
        }

        using var beforeEvening = new GreetingApi(17);

        Assert.DoesNotContain("Buonasera", await beforeEvening.GetTextAsync("name=Anna&lang=it"));
    }

    [Fact]
    [Trait("ac", "AC-042-01")]
    public async Task Italian_greeting_says_buongiorno_in_the_morning_and_during_the_day()
    {
        foreach (var (hour, query) in new[] { (8, "name=Anna&lang=it"), (10, "name=Anna&lang=it"), (17, "name=Anna&lang=it"), (15, "name=Anna&lang=IT") })
        {
            using var api = new GreetingApi(hour);

            Assert.Equal("Buongiorno, Anna!", await api.GetTextAsync(query));
        }
    }

    [Fact]
    [Trait("ac", "AC-042-02")]
    public async Task Italian_greeting_without_a_name_addresses_the_world_as_mondo()
    {
        foreach (var (hour, query, expected) in new[]
        {
            (15, "lang=it", "Buongiorno, mondo!"),
            (8, "name=%20%20&lang=it", "Buongiorno, mondo!"),
            (20, "name=&lang=it", "Buonasera, mondo!"),
        })
        {
            using var api = new GreetingApi(hour);

            Assert.Equal(expected, await api.GetTextAsync(query));
        }
    }
}
