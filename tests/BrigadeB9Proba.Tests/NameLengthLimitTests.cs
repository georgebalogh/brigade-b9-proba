using System.Net;

namespace BrigadeB9Proba.Tests;

// Check that a name of exactly 40 characters after trimming is still greeted.
public class NameLengthLimitTests
{
    static readonly string FortyLetters = new('a', 40);

    [Theory]
    [Trait("ac", "AC-006-02")]
    [InlineData("name=", "", "Hello, ")]
    [InlineData("name=%20%20", "%20%20", "Hello, ")]
    [InlineData("name=", "&lang=hu", "Szia, ")]
    public async Task A_name_of_exactly_40_characters_is_still_greeted(string prefix, string suffix, string salutation)
    {
        var query = prefix + FortyLetters + suffix;
        using var api = new GreetingApi(15);
        using var client = api.CreateClient();

        using var response = await client.GetAsync($"/api/greeting?{query}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(salutation + "A" + new string('a', 19) + "…!", await api.GetTextAsync(query));
    }

    [Theory]
    [Trait("ac", "AC-006-01")]
    [InlineData(15, "name=", 'a', 41, "")]
    [InlineData(8, "name=", 'a', 41, "&lang=hu")]
    [InlineData(20, "name=", 'b', 60, "&lang=de")]
    [InlineData(15, "name=%20%20", 'a', 41, "%20%20")]
    public async Task A_name_longer_than_40_characters_is_rejected_with_an_error_message(int hour, string prefix, char letter, int count, string suffix)
    {
        var query = prefix + new string(letter, count) + suffix;
        using var api = new GreetingApi(hour);
        using var client = api.CreateClient();

        using var response = await client.GetAsync($"/api/greeting?{query}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("text/plain", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("The name is too long (max. 40 characters).", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }
}
