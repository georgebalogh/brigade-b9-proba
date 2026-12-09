using System.Text.Json;

namespace BrigadeB9Proba.Tests;

// Check that the optional lang query parameter selects the greeting language and is published in the API description.
public class LanguageSelectionTests
{
    [Fact]
    [Trait("ac", "AC-D-003")]
    public async Task The_lang_query_parameter_selects_the_greeting_language()
    {
        using var afternoon = new GreetingApi(15);

        Assert.Equal("Szia, Anna!", await afternoon.GetTextAsync("name=Anna&lang=hu"));
        Assert.Equal("Hallo, Anna!", await afternoon.GetTextAsync("name=Anna&lang=de"));
        Assert.Equal("Hello, Anna!", await afternoon.GetTextAsync("name=Anna"));

        using var morning = new GreetingApi(8);
        using var client = morning.CreateClient();
        var json = await client.GetStringAsync("/openapi/v1.json", TestContext.Current.CancellationToken);
        using var document = JsonDocument.Parse(json);
        var parameters = document.RootElement
            .GetProperty("paths").GetProperty("/api/greeting")
            .GetProperty("get").GetProperty("parameters")
            .EnumerateArray();
        var lang = Assert.Single(parameters, p => p.GetProperty("name").GetString() == "lang");

        Assert.Equal("query", lang.GetProperty("in").GetString());
        Assert.False(lang.TryGetProperty("required", out var required) && required.GetBoolean());
    }
}
