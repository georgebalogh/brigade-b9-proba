using System.Net;
using System.Text.Json;

namespace BrigadeB9Proba.Tests;

// Check that names longer than 20 characters after trimming are greeted with their first 20 characters and "…",
// that names of at most 20 characters after trimming are greeted without shortening,
// that names longer than 40 characters are still rejected instead of shortened,
// and that the greeting history and statistics keep the full long name.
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

    public static TheoryData<int, string, string> LongNames => new()
    {
        { 15, "name=Maximilianus%20Augustinus", "Hello, Maximilianus Augusti…!" },
        { 15, "name=" + new string('a', 21), "Hello, A" + new string('a', 19) + "…!" },
        { 8, "name=%20%20maximilianus%20augustinus%20&lang=hu", "Jó reggelt, Maximilianus augusti…!" },
        { 20, "name=" + new string('b', 40) + "&lang=de", "Hallo, B" + new string('b', 19) + "…!" },
        { 15, "name=" + new string('a', 19) + "%F0%9F%98%80bb", "Hello, A" + new string('a', 18) + "😀…!" },
    };

    [Theory]
    [Trait("ac", "AC-020-01")]
    [MemberData(nameof(LongNames))]
    public async Task Name_longer_than_20_characters_is_shortened_with_an_ellipsis(int hour, string query, string expected)
    {
        using var api = new GreetingApi(hour);

        Assert.Equal(expected, await api.GetTextAsync(query));
    }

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

    [Fact]
    [Trait("ac", "AC-020-04")]
    public async Task History_and_statistics_keep_the_full_long_name()
    {
        using var history = new GreetingApi(15);
        await history.GetTextAsync("name=Maximilianus%20Augustinus");
        Assert.Equal([("Maximilianus Augustinus", "en")], HistoryEntries(await GetHistoryAsync(history)));

        using var stats = new GreetingApi(15);
        await stats.GetTextAsync("name=Maximilianus%20Augustinus");
        await stats.GetTextAsync("name=Maximilianus%20Augustinus");
        await stats.GetTextAsync("name=Maximilianus%20Augustina");
        Assert.Equal(
            [("Maximilianus Augustinus", 2L), ("Maximilianus Augustina", 1L)],
            TopNames(await GetStatsAsync(stats)));

        using var hungarian = new GreetingApi(8);
        await hungarian.GetTextAsync("name=maximilianus%20augustinus&lang=hu");
        Assert.Equal([("Maximilianus augustinus", "hu")], HistoryEntries(await GetHistoryAsync(hungarian)));
    }

    static List<(string Name, string Language)> HistoryEntries(JsonElement history)
    {
        Assert.Equal(JsonValueKind.Array, history.ValueKind);
        return history.EnumerateArray()
            .Select(e => (e.GetProperty("name").GetString()!, e.GetProperty("language").GetString()!))
            .ToList();
    }

    static List<(string Name, long Count)> TopNames(JsonElement stats)
    {
        var topNames = stats.GetProperty("topNames");
        Assert.Equal(JsonValueKind.Array, topNames.ValueKind);
        return topNames.EnumerateArray()
            .Select(e => (e.GetProperty("name").GetString()!, e.GetProperty("count").GetInt64()))
            .ToList();
    }

    static Task<JsonElement> GetHistoryAsync(GreetingApi api) => GetJsonAsync(api, "/api/greeting/history");

    static Task<JsonElement> GetStatsAsync(GreetingApi api) => GetJsonAsync(api, "/api/greeting/stats");

    static async Task<JsonElement> GetJsonAsync(GreetingApi api, string path)
    {
        using var client = api.CreateClient();
        using var response = await client.GetAsync(path, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        using var document = JsonDocument.Parse(body);
        return document.RootElement.Clone();
    }
}
