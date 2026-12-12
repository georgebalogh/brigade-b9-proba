namespace BrigadeB9Proba.Tests;

// Check that Italian callers are greeted with "Buonasera" from 18:00 local time and not before.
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
}
