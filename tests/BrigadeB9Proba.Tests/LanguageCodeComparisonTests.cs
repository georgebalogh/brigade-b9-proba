namespace BrigadeB9Proba.Tests;

// Check that the Hungarian code matches under invariant-culture, case-insensitive comparison.
public class LanguageCodeComparisonTests
{
    [Theory]
    [Trait("ac", "AC-D-007")]
    [InlineData(15, "name=Anna&lang=h%C2%ADu", "Szia, Anna!")]
    [InlineData(8, "name=Anna&lang=H%C2%ADU", "Jó reggelt, Anna!")]
    [InlineData(15, "lang=h%C2%ADu", "Szia, világ!")]
    [InlineData(15, "name=Anna&lang=HU", "Szia, Anna!")]
    public async Task Hungarian_code_is_matched_with_invariant_culture_ignoring_case(int hour, string query, string expected)
    {
        using var api = new GreetingApi(hour);

        Assert.Equal(expected, await api.GetTextAsync(query));
    }
}
