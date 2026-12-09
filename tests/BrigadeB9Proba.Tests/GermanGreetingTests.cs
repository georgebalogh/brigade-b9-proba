namespace BrigadeB9Proba.Tests;

// Check the German greeting through the real endpoint at chosen hours of the day.
public class GermanGreetingTests
{
    [Theory]
    [Trait("ac", "AC-003-01")]
    [InlineData(8, "de", "Guten Morgen, Anna!")]
    [InlineData(15, "de", "Hallo, Anna!")]
    [InlineData(10, "de", "Hallo, Anna!")]
    [InlineData(8, "DE", "Guten Morgen, Anna!")]
    [InlineData(15, "De", "Hallo, Anna!")]
    public async Task German_callers_are_greeted_in_German_by_time_of_day(int hour, string lang, string expected)
    {
        using var api = new GreetingApi(hour);

        Assert.Equal(expected, await api.GetTextAsync($"name=Anna&lang={lang}"));
    }
}
