using System.Net;
using System.Text.Json;

namespace BrigadeB9Proba.Tests;

// Check that the statistics endpoint reports how many greetings were served today.
public class GreetingStatsTests
{
    [Fact]
    [Trait("ac", "AC-016-01")]
    public async Task The_stats_report_the_number_of_greetings_served_today()
    {
        using var fresh = new GreetingApi(15);
        Assert.Equal(0, (await GetStatsAsync(fresh)).GetProperty("today").GetInt64());

        using var three = new GreetingApi(15);
        await three.GetTextAsync("name=Anna");
        await three.GetTextAsync("name=Anna&lang=hu");
        await three.GetTextAsync("");
        Assert.Equal(3, (await GetStatsAsync(three)).GetProperty("today").GetInt64());

        using var rejected = new GreetingApi(15);
        await rejected.GetTextAsync("name=Anna");
        using var client = rejected.CreateClient();
        using var tooLong = await client.GetAsync(
            "/api/greeting?name=" + new string('a', 41), TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, tooLong.StatusCode);
        using var count = await client.GetAsync("/api/greeting/count", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, count.StatusCode);
        Assert.Equal(1, (await GetStatsAsync(rejected)).GetProperty("today").GetInt64());
        Assert.Equal(1, (await GetStatsAsync(rejected)).GetProperty("today").GetInt64());
    }

    [Fact]
    [Trait("ac", "AC-016-02")]
    public async Task On_a_new_day_the_count_of_todays_greetings_starts_from_zero()
    {
        using var nextDay = new GreetingApi(15);
        await nextDay.GetTextAsync("name=Anna");
        await nextDay.GetTextAsync("name=Anna");
        nextDay.Advance(TimeSpan.FromHours(10));
        Assert.Equal(0, (await GetStatsAsync(nextDay)).GetProperty("today").GetInt64());
        await nextDay.GetTextAsync("name=Anna");
        Assert.Equal(1, (await GetStatsAsync(nextDay)).GetProperty("today").GetInt64());

        using var midnight = new GreetingApi(23);
        await midnight.GetTextAsync("name=Anna");
        midnight.Advance(TimeSpan.FromMinutes(59));
        Assert.Equal(1, (await GetStatsAsync(midnight)).GetProperty("today").GetInt64());
        midnight.Advance(TimeSpan.FromMinutes(1));
        Assert.Equal(0, (await GetStatsAsync(midnight)).GetProperty("today").GetInt64());
    }

    [Fact]
    [Trait("ac", "AC-017-01")]
    public async Task The_stats_report_the_number_of_greetings_given_in_each_language()
    {
        using var fresh = new GreetingApi(15);
        Assert.Empty(ByLanguage(await GetStatsAsync(fresh)));

        using var mixedCase = new GreetingApi(15);
        await mixedCase.GetTextAsync("name=Anna&lang=hu");
        await mixedCase.GetTextAsync("name=Ben&lang=HU");
        await mixedCase.GetTextAsync("name=Anna&lang=de");
        Assert.Equal(
            new Dictionary<string, long> { ["hu"] = 2, ["de"] = 1 },
            ByLanguage(await GetStatsAsync(mixedCase)));

        using var morning = new GreetingApi(8);
        await morning.GetTextAsync("lang=h%C2%ADu");
        await morning.GetTextAsync("name=Anna&lang=De");
        Assert.Equal(
            new Dictionary<string, long> { ["hu"] = 1, ["de"] = 1 },
            ByLanguage(await GetStatsAsync(morning)));

        using var english = new GreetingApi(15);
        await english.GetTextAsync("name=Anna");
        await english.GetTextAsync("name=Anna");
        await english.GetTextAsync("name=Anna");
        await english.GetTextAsync("name=Anna&lang=hu");
        Assert.Equal(
            new Dictionary<string, long> { ["en"] = 3, ["hu"] = 1 },
            ByLanguage(await GetStatsAsync(english)));
    }

    [Fact]
    [Trait("ac", "AC-017-02")]
    public async Task Greetings_requested_without_a_language_count_as_English()
    {
        using var noLanguage = new GreetingApi(15);
        await noLanguage.GetTextAsync("");
        await noLanguage.GetTextAsync("name=Anna");
        Assert.Equal(
            new Dictionary<string, long> { ["en"] = 2 },
            ByLanguage(await GetStatsAsync(noLanguage)));

        using var emptyLanguage = new GreetingApi(8);
        await emptyLanguage.GetTextAsync("name=Anna&lang=");
        Assert.Equal(
            new Dictionary<string, long> { ["en"] = 1 },
            ByLanguage(await GetStatsAsync(emptyLanguage)));

        using var evening = new GreetingApi(20);
        await evening.GetTextAsync("name=Anna");
        await evening.GetTextAsync("name=Anna&lang=de");
        Assert.Equal(
            new Dictionary<string, long> { ["en"] = 1, ["de"] = 1 },
            ByLanguage(await GetStatsAsync(evening)));
    }

    [Fact]
    [Trait("ac", "AC-017-03")]
    public async Task Greetings_with_an_unknown_language_code_count_as_English()
    {
        using var unknown = new GreetingApi(15);
        await unknown.GetTextAsync("name=Anna&lang=xx");
        await unknown.GetTextAsync("name=Anna&lang=fr");
        Assert.Equal(
            new Dictionary<string, long> { ["en"] = 2 },
            ByLanguage(await GetStatsAsync(unknown)));

        using var explicitEnglish = new GreetingApi(15);
        await explicitEnglish.GetTextAsync("name=Anna&lang=en");
        await explicitEnglish.GetTextAsync("name=Anna&lang=EN");
        Assert.Equal(
            new Dictionary<string, long> { ["en"] = 2 },
            ByLanguage(await GetStatsAsync(explicitEnglish)));

        using var accented = new GreetingApi(15);
        await accented.GetTextAsync("name=Anna&lang=h%C3%BC");
        await accented.GetTextAsync("name=Anna&lang=hu");
        Assert.Equal(
            new Dictionary<string, long> { ["en"] = 1, ["hu"] = 1 },
            ByLanguage(await GetStatsAsync(accented)));

        using var leadingSpace = new GreetingApi(15);
        await leadingSpace.GetTextAsync("lang=%20hu");
        Assert.Equal(
            new Dictionary<string, long> { ["en"] = 1 },
            ByLanguage(await GetStatsAsync(leadingSpace)));
    }

    [Fact]
    [Trait("ac", "AC-018-01")]
    public async Task The_stats_show_the_five_most_often_greeted_names()
    {
        using var fresh = new GreetingApi(15);
        Assert.Empty(TopNames(await GetStatsAsync(fresh)));

        using var three = new GreetingApi(15);
        await GreetAsync(three, "name=Anna", 3);
        await GreetAsync(three, "name=Ben", 1);
        await GreetAsync(three, "name=Cecil", 2);
        Assert.Equal([("Anna", 3L), ("Cecil", 2L), ("Ben", 1L)], TopNames(await GetStatsAsync(three)));

        using var many = new GreetingApi(15);
        await GreetAsync(many, "name=Anna", 3);
        await GreetAsync(many, "name=Ben", 2);
        await GreetAsync(many, "name=Cecil", 2);
        await GreetAsync(many, "name=Gabi", 1);
        await GreetAsync(many, "name=Feri", 1);
        await GreetAsync(many, "name=Emil", 1);
        await GreetAsync(many, "name=Dora", 1);
        Assert.Equal(
            [("Anna", 3L), ("Ben", 2L), ("Cecil", 2L), ("Dora", 1L), ("Emil", 1L)],
            TopNames(await GetStatsAsync(many)));

        using var unnamed = new GreetingApi(15);
        await unnamed.GetTextAsync("");
        await unnamed.GetTextAsync("name=%20%20");
        await unnamed.GetTextAsync("lang=hu");
        await unnamed.GetTextAsync("name=Anna");
        Assert.Equal([("Anna", 1L)], TopNames(await GetStatsAsync(unnamed)));

        using var normalized = new GreetingApi(15);
        await normalized.GetTextAsync("name=anna");
        await normalized.GetTextAsync("name=%20Anna%20");
        await normalized.GetTextAsync("name=Anna&lang=de");
        Assert.Equal([("Anna", 3L)], TopNames(await GetStatsAsync(normalized)));

        using var accented = new GreetingApi(15);
        await accented.GetTextAsync("name=Zoe");
        await accented.GetTextAsync("name=%C3%89va");
        await accented.GetTextAsync("name=Anna");
        Assert.Equal(
            [("Anna", 1L), ("Éva", 1L), ("Zoe", 1L)],
            TopNames(await GetStatsAsync(accented)));
    }

    [Fact]
    [Trait("ac", "AC-D-022")]
    public async Task The_overview_is_one_object_with_today_byLanguage_and_topNames()
    {
        using var fresh = new GreetingApi(15);
        var empty = await GetStatsAsync(fresh);
        AssertOverviewShape(empty);
        Assert.Equal(0, empty.GetProperty("today").GetInt64());
        Assert.Empty(empty.GetProperty("byLanguage").EnumerateObject());
        Assert.Empty(empty.GetProperty("topNames").EnumerateArray());

        using var greeted = new GreetingApi(15);
        await greeted.GetTextAsync("name=Anna&lang=hu");
        AssertOverviewShape(await GetStatsAsync(greeted));

        using var published = new GreetingApi(15);
        using var client = published.CreateClient();
        var json = await client.GetStringAsync("/openapi/v1.json", TestContext.Current.CancellationToken);
        using var document = JsonDocument.Parse(json);
        var stats = document.RootElement.GetProperty("paths").GetProperty("/api/greeting/stats");
        Assert.True(stats.TryGetProperty("get", out _));
    }

    static void AssertOverviewShape(JsonElement stats)
    {
        Assert.Equal(JsonValueKind.Object, stats.ValueKind);
        Assert.Equal(
            new Dictionary<string, JsonValueKind>
            {
                ["today"] = JsonValueKind.Number,
                ["byLanguage"] = JsonValueKind.Object,
                ["topNames"] = JsonValueKind.Array,
            },
            stats.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.ValueKind, StringComparer.Ordinal));
    }

    static async Task GreetAsync(GreetingApi api, string query, int times)
    {
        for (var i = 0; i < times; i++)
        {
            await api.GetTextAsync(query);
        }
    }

    static List<(string Name, long Count)> TopNames(JsonElement stats)
    {
        var topNames = stats.GetProperty("topNames");
        Assert.Equal(JsonValueKind.Array, topNames.ValueKind);
        return topNames.EnumerateArray()
            .Select(e => (e.GetProperty("name").GetString()!, e.GetProperty("count").GetInt64()))
            .ToList();
    }

    static Dictionary<string, long> ByLanguage(JsonElement stats)
    {
        var byLanguage = stats.GetProperty("byLanguage");
        Assert.Equal(JsonValueKind.Object, byLanguage.ValueKind);
        return byLanguage.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetInt64(), StringComparer.Ordinal);
    }

    static async Task<JsonElement> GetStatsAsync(GreetingApi api)
    {
        using var client = api.CreateClient();
        using var response = await client.GetAsync("/api/greeting/stats", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        using var document = JsonDocument.Parse(body);
        return document.RootElement.Clone();
    }
}
