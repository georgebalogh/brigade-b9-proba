namespace BrigadeB9Proba.Tests;

// Check that names are greeted with a capital first letter and otherwise as entered.
public class NameCapitalizationTests
{
    [Theory]
    [Trait("ac", "AC-011-01")]
    [InlineData(15, "name=anna", "Hello, Anna!")]
    [InlineData(8, "name=anna&lang=hu", "Jó reggelt, Anna!")]
    [InlineData(15, "name=%20%20ben%20", "Hello, Ben!")]
    [InlineData(20, "name=%C3%A9va&lang=de", "Hallo, Éva!")]
    [InlineData(15, "name=mcDonald", "Hello, McDonald!")]
    public async Task Lowercase_name_is_greeted_with_a_capital_first_letter(int hour, string query, string expected)
    {
        using var api = new GreetingApi(hour);

        Assert.Equal(expected, await api.GetTextAsync(query));
    }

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
