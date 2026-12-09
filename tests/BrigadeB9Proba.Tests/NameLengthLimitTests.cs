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
        Assert.Equal(salutation + FortyLetters + "!", await api.GetTextAsync(query));
    }
}
