using System.Net;
using System.Text.Json;

namespace BrigadeB9Proba.Tests;

// Check that the greeting endpoint answers in unchanged English when no language is chosen.
public class DefaultLanguageGreetingTests
{
    [Fact]
    [Trait("ac", "AC-D-004")]
    public async Task Without_lang_the_endpoint_returns_the_unchanged_English_greeting()
    {
        using var morning = new GreetingApi(8);
        Assert.Equal("Good morning, Anna!", await morning.GetTextAsync("name=Anna"));

        using var tenOClock = new GreetingApi(10);
        Assert.Equal("Hello, Anna!", await tenOClock.GetTextAsync("name=Anna"));

        using var afternoon = new GreetingApi(15);
        Assert.Equal("Hello, Ben!", await afternoon.GetTextAsync("name=%20%20Ben%20"));
        Assert.Equal("Hello, world!", await afternoon.GetTextAsync(""));
        Assert.Equal("Hello, Anna!", await afternoon.GetTextAsync("name=Anna&lang="));

        using var client = afternoon.CreateClient();
        using var response = await client.GetAsync("/api/greeting?name=Anna", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        using var document = JsonDocument.Parse(body);
        var property = Assert.Single(document.RootElement.EnumerateObject());
        Assert.Equal("text", property.Name);
        Assert.Equal("Hello, Anna!", property.Value.GetString());
    }
}
