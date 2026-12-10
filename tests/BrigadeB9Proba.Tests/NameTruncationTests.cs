using System.Net;

namespace BrigadeB9Proba.Tests;

// Check that names of at most 20 characters after trimming are greeted without shortening,
// and that names longer than 40 characters are still rejected instead of shortened.
public class NameTruncationTests
{
    public static TheoryData<int, string, string> ShortNames => new()
    {
        { 15, "name=Maximilianus%20Augusti", "Hello, Maximilianus Augusti!" },
        { 15, "name=" + new string('a', 20), "Hello, A" + new string('a', 19) + "!" },
        { 8, "name=%20%20Maximilianus%20Augusti%20%20&lang=hu", "Jó reggelt, Maximilianus Augusti!" },
        { 20, "name=Anna&lang=de", "Hallo, Anna!" },
    };

    public static TheoryData<int, string> TooLongNames => new()
    {
        { 15, "name=Maximilianus%20Augustinus%20Aurelius%20Antonius" },
        { 8, "name=" + new string('a', 41) + "&lang=hu" },
        { 20, "name=" + new string('b', 100) + "&lang=de" },
    };

    [Theory]
    [Trait("ac", "AC-020-02")]
    [MemberData(nameof(ShortNames))]
    public async Task Name_of_20_characters_or_fewer_is_greeted_unchanged(int hour, string query, string expected)
    {
        using var api = new GreetingApi(hour);

        Assert.Equal(expected, await api.GetTextAsync(query));
    }

    [Theory]
    [Trait("ac", "AC-020-03")]
    [MemberData(nameof(TooLongNames))]
    public async Task Name_longer_than_40_characters_is_rejected_not_shortened(int hour, string query)
    {
        using var api = new GreetingApi(hour);
        using var client = api.CreateClient();

        using var response = await client.GetAsync($"/api/greeting?{query}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("text/plain", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("The name is too long (max. 40 characters).", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }
}
