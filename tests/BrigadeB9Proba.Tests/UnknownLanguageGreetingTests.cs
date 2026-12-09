using System.Net;

namespace BrigadeB9Proba.Tests;

// Check that an unknown language code falls back to the English greeting instead of failing.
public class UnknownLanguageGreetingTests
{
    [Theory]
    [Trait("ac", "AC-004-01")]
    [InlineData(8, "name=Anna&lang=xx", "Good morning, Anna!")]
    [InlineData(15, "name=Anna&lang=fr", "Hello, Anna!")]
    [InlineData(10, "name=Anna&lang=fr", "Hello, Anna!")]
    [InlineData(8, "name=Anna&lang=XX", "Good morning, Anna!")]
    [InlineData(15, "name=Anna&lang=Fr", "Hello, Anna!")]
    [InlineData(15, "name=Anna&lang=en", "Hello, Anna!")]
    [InlineData(15, "lang=xx", "Hello, world!")]
    [InlineData(8, "name=&lang=FR", "Good morning, world!")]
    public async Task Unknown_language_codes_get_the_English_greeting(int hour, string query, string expected)
    {
        using var api = new GreetingApi(hour);
        using var client = api.CreateClient();

        using var response = await client.GetAsync($"/api/greeting?{query}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expected, await api.GetTextAsync(query));
    }
}
