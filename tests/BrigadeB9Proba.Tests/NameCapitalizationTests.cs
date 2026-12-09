namespace BrigadeB9Proba.Tests;

// Check that a name already starting with a capital letter is greeted exactly as entered.
public class NameCapitalizationTests
{
    [Theory]
    [Trait("ac", "AC-011-02")]
    [InlineData(15, "name=Anna", "Hello, Anna!")]
    [InlineData(15, "name=McDonald&lang=hu", "Szia, McDonald!")]
    [InlineData(8, "name=ANNA&lang=de", "Guten Morgen, ANNA!")]
    public async Task Capitalized_name_is_greeted_exactly_as_entered(int hour, string query, string expected)
    {
        using var api = new GreetingApi(hour);

        Assert.Equal(expected, await api.GetTextAsync(query));
    }
}
