namespace BrigadeB9Proba.Tests;

// Check the Hungarian greeting through the real endpoint at chosen hours of the day.
public class HungarianGreetingTests
{
    [Theory]
    [Trait("ac", "AC-002-01")]
    [InlineData(8, "hu", "Jó reggelt, Anna!")]
    [InlineData(15, "hu", "Szia, Anna!")]
    [InlineData(10, "hu", "Szia, Anna!")]
    [InlineData(8, "HU", "Jó reggelt, Anna!")]
    [InlineData(15, "Hu", "Szia, Anna!")]
    public async Task Hungarian_callers_are_greeted_in_Hungarian_by_time_of_day(int hour, string lang, string expected)
    {
        using var api = new GreetingApi(hour);

        Assert.Equal(expected, await api.GetTextAsync($"name=Anna&lang={lang}"));
    }

    [Theory]
    [Trait("ac", "AC-002-02")]
    [InlineData(15, "lang=hu", "Szia, világ!")]
    [InlineData(15, "name=%20%20&lang=hu", "Szia, világ!")]
    [InlineData(8, "name=&lang=hu", "Jó reggelt, világ!")]
    [InlineData(15, "lang=HU", "Szia, világ!")]
    public async Task Hungarian_callers_without_a_name_greet_the_world_in_Hungarian(int hour, string query, string expected)
    {
        using var api = new GreetingApi(hour);

        Assert.Equal(expected, await api.GetTextAsync(query));
    }
}
