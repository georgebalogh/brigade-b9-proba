using System.Net;
using System.Text.Json;

namespace BrigadeB9Proba.Tests;

// Check that the languages endpoint lists the supported language codes in alphabetical order.
public class SupportedLanguagesTests
{
    [Fact]
    [Trait("ac", "AC-021-01")]
    public async Task The_languages_endpoint_lists_the_supported_codes_in_alphabetical_order()
    {
        using var fresh = new GreetingApi(15);
        Assert.Equal(["de", "en", "hu"], Codes(await GetLanguagesAsync(fresh)));

        using var afterRequests = new GreetingApi(15);
        await afterRequests.GetTextAsync("name=Anna&lang=hu");
        await afterRequests.GetTextAsync("name=Anna&lang=xx");
        Assert.Equal(["de", "en", "hu"], Codes(await GetLanguagesAsync(afterRequests)));

        using var greeting = new GreetingApi(15);
        var greetings = new List<string>();
        foreach (var code in Codes(await GetLanguagesAsync(greeting)))
        {
            greetings.Add(await greeting.GetTextAsync("name=Anna&lang=" + code));
        }
        Assert.Equal(["Hallo, Anna!", "Hello, Anna!", "Szia, Anna!"], greetings);
    }

    static List<string> Codes(JsonElement languages)
    {
        Assert.Equal(JsonValueKind.Array, languages.ValueKind);
        return languages.EnumerateArray()
            .Select(e =>
            {
                Assert.Equal(JsonValueKind.String, e.ValueKind);
                return e.GetString()!;
            })
            .ToList();
    }

    static async Task<JsonElement> GetLanguagesAsync(GreetingApi api)
    {
        using var client = api.CreateClient();
        using var response = await client.GetAsync("/api/languages", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        using var document = JsonDocument.Parse(body);
        return document.RootElement.Clone();
    }
}
