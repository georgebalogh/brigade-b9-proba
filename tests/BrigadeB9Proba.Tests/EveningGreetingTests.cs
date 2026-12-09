namespace BrigadeB9Proba.Tests;

// Check that from 18:00 the English greeting says "Good evening" while Hungarian and German keep their daytime phrase.
public class EveningGreetingTests
{
    [Theory]
    [Trait("ac", "AC-005-01")]
    [InlineData(18, "name=Anna", "Good evening, Anna!")]
    [InlineData(23, "name=Anna", "Good evening, Anna!")]
    [InlineData(20, "", "Good evening, world!")]
    [InlineData(20, "name=Anna&lang=xx", "Good evening, Anna!")]
    [InlineData(20, "name=Anna&lang=hu", "Szia, Anna!")]
    [InlineData(20, "name=Anna&lang=de", "Hallo, Anna!")]
    public async Task English_greeting_says_good_evening_from_six_pm(int hour, string query, string expected)
    {
        using var api = new GreetingApi(hour);

        Assert.Equal(expected, await api.GetTextAsync(query));
    }
}
