namespace BrigadeB9Proba.Tests;

// Check that Spanish callers are greeted with "Hola" at any time of day.
public class SpanishGreetingTests
{
    [Fact]
    [Trait("ac", "AC-036-01")]
    public async Task Spanish_greeting_says_hola_at_any_time_of_day()
    {
        foreach (var (hour, query) in new[] { (8, "name=Anna&lang=es"), (15, "name=Anna&lang=es"), (20, "name=Anna&lang=es"), (0, "name=Anna&lang=ES") })
        {
            using var api = new GreetingApi(hour);

            Assert.Equal("Hola, Anna!", await api.GetTextAsync(query));
        }
    }
}
