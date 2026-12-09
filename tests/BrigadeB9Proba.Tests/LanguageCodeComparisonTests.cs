using System.Net;

namespace BrigadeB9Proba.Tests;

// Check that the Hungarian and German codes match under invariant-culture, case-insensitive comparison.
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

    [Theory]
    [Trait("ac", "AC-D-008")]
    [InlineData(8, "name=Anna&lang=D%C2%ADE", "Guten Morgen, Anna!")]
    [InlineData(15, "name=Anna&lang=d%C2%ADe", "Hallo, Anna!")]
    [InlineData(15, "lang=d%C2%ADe", "Hallo, Welt!")]
    [InlineData(8, "lang=De", "Guten Morgen, Welt!")]
    public async Task German_code_is_matched_with_invariant_culture_ignoring_case(int hour, string query, string expected)
    {
        using var api = new GreetingApi(hour);

        Assert.Equal(expected, await api.GetTextAsync(query));
    }

    [Theory]
    [Trait("ac", "AC-D-009")]
    [InlineData(15, "name=Anna&lang=h%C3%BC", "Hello, Anna!")]
    [InlineData(8, "name=Anna&lang=d%C3%A9", "Good morning, Anna!")]
    [InlineData(15, "name=Anna&lang=hu-HU", "Hello, Anna!")]
    [InlineData(15, "lang=%20hu", "Hello, world!")]
    public async Task Codes_differing_beyond_letter_case_fall_back_to_English(int hour, string query, string expected)
    {
        using var api = new GreetingApi(hour);
        using var client = api.CreateClient();

        using var response = await client.GetAsync($"/api/greeting?{query}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expected, await api.GetTextAsync(query));
    }

    [Theory]
    [Trait("ac", "AC-D-010")]
    [InlineData(15, "name=Anna&lang=H%C2%ADU", "Szia, Anna!")]
    [InlineData(15, "name=Anna&lang=D%C2%ADe", "Hallo, Anna!")]
    [InlineData(15, "name=Anna", "Hello, Anna!")]
    [InlineData(8, "name=Anna&lang=", "Good morning, Anna!")]
    public async Task Lang_selects_the_language_and_missing_or_empty_lang_stays_English(int hour, string query, string expected)
    {
        using var api = new GreetingApi(hour);

        Assert.Equal(expected, await api.GetTextAsync(query));
    }
}
