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
