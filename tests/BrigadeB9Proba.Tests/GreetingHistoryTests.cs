using System.Diagnostics;
using System.Net;
using System.Text.Json;
using BrigadeB9Proba.Greetings;
using Microsoft.Extensions.DependencyInjection;

namespace BrigadeB9Proba.Tests;

// Check that the history endpoint lists the latest greetings, newest first.
public class GreetingHistoryTests
{
    [Fact]
    [Trait("ac", "AC-019-01")]
    public async Task The_history_lists_the_last_ten_greetings_newest_first_with_name_language_and_time()
    {
        using var mixed = new GreetingApi(15);
        await mixed.GetTextAsync("name=Anna");
        mixed.Advance(TimeSpan.FromMinutes(1));
        await mixed.GetTextAsync("name=Ben&lang=hu");
        mixed.Advance(TimeSpan.FromMinutes(1));
        await mixed.GetTextAsync("lang=de");
        Assert.Equal(
            [("Welt", "de", At(15, 2)), ("Ben", "hu", At(15, 1)), ("Anna", "en", At(15, 0))],
            Entries(await GetHistoryAsync(mixed)));

        using var twelve = new GreetingApi(15);
        for (var i = 1; i <= 12; i++)
        {
            await twelve.GetTextAsync("name=Guest" + i);
            twelve.Advance(TimeSpan.FromMinutes(1));
        }
        Assert.Equal(
            Enumerable.Range(3, 10).Reverse().Select(i => ("Guest" + i, "en", At(15, i - 1))).ToList(),
            Entries(await GetHistoryAsync(twelve)));

        using var normalized = new GreetingApi(8);
        await normalized.GetTextAsync("name=%20anna%20&lang=HU");
        normalized.Advance(TimeSpan.FromMinutes(1));
        await normalized.GetTextAsync("name=Cecil&lang=xx");
        Assert.Equal(
            [("Cecil", "en", At(8, 1)), ("Anna", "hu", At(8, 0))],
            Entries(await GetHistoryAsync(normalized)));

        using var others = new GreetingApi(15);
        await others.GetTextAsync("name=Anna");
        using var client = others.CreateClient();
        using var tooLong = await client.GetAsync(
            "/api/greeting?name=" + new string('a', 41), TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, tooLong.StatusCode);
        using var count = await client.GetAsync("/api/greeting/count", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, count.StatusCode);
        using var stats = await client.GetAsync("/api/greeting/stats", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, stats.StatusCode);
        Assert.Equal([("Anna", "en", At(15, 0))], Entries(await GetHistoryAsync(others)));
        Assert.Equal([("Anna", "en", At(15, 0))], Entries(await GetHistoryAsync(others)));
    }

    [Fact]
    [Trait("ac", "AC-019-02")]
    public async Task Before_any_greeting_the_history_is_an_empty_list()
    {
        using var fresh = new GreetingApi(15);
        var history = await GetHistoryAsync(fresh);
        Assert.Equal(JsonValueKind.Array, history.ValueKind);
        Assert.Equal(0, history.GetArrayLength());

        using var others = new GreetingApi(15);
        using var client = others.CreateClient();
        using var tooLong = await client.GetAsync(
            "/api/greeting?name=" + new string('a', 41), TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, tooLong.StatusCode);
        using var count = await client.GetAsync("/api/greeting/count", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, count.StatusCode);
        using var stats = await client.GetAsync("/api/greeting/stats", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, stats.StatusCode);
        var afterOthers = await GetHistoryAsync(others);
        Assert.Equal(JsonValueKind.Array, afterOthers.ValueKind);
        Assert.Equal(0, afterOthers.GetArrayLength());
    }

    [Fact]
    [Trait("ac", "AC-019-03")]
    public async Task The_history_opens_within_200_milliseconds_and_never_holds_more_than_ten_greetings()
    {
        using var api = new GreetingApi(15);
        var service = api.Services.GetRequiredService<GreetingService>();
        for (var i = 0; i < 10000; i++)
        {
            service.For("Anna");
        }
        Assert.Equal(10, (await GetHistoryAsync(api)).GetArrayLength());
        for (var i = 0; i < 20; i++)
        {
            var stopwatch = Stopwatch.StartNew();
            var history = await GetHistoryAsync(api);
            stopwatch.Stop();
            Assert.Equal(10, history.GetArrayLength());
            Assert.InRange(stopwatch.Elapsed, TimeSpan.Zero, TimeSpan.FromMilliseconds(200));
        }

        var direct = new GreetingHistory();
        var start = new DateTimeOffset(2026, 10, 17, 15, 0, 0, TimeSpan.Zero);
        for (var i = 1; i <= 100000; i++)
        {
            direct.Add(new GreetingHistoryEntry("Guest" + i, "en", start.AddSeconds(i)));
        }
        var latest = direct.Latest();
        Assert.Equal(10, latest.Count);
        Assert.Equal(new GreetingHistoryEntry("Guest100000", "en", start.AddSeconds(100000)), latest[0]);
        Assert.Equal(new GreetingHistoryEntry("Guest99991", "en", start.AddSeconds(99991)), latest[9]);
    }

    static DateTimeOffset At(int hour, int minute) => new(2026, 10, 17, hour, minute, 0, TimeSpan.Zero);

    static List<(string Name, string Language, DateTimeOffset Timestamp)> Entries(JsonElement history)
    {
        Assert.Equal(JsonValueKind.Array, history.ValueKind);
        return history.EnumerateArray()
            .Select(e =>
            {
                Assert.Equal(JsonValueKind.Object, e.ValueKind);
                Assert.Equal(
                    ["language", "name", "timestamp"],
                    e.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal).ToArray());
                return (
                    e.GetProperty("name").GetString()!,
                    e.GetProperty("language").GetString()!,
                    e.GetProperty("timestamp").GetDateTimeOffset());
            })
            .ToList();
    }

    static async Task<JsonElement> GetHistoryAsync(GreetingApi api)
    {
        using var client = api.CreateClient();
        using var response = await client.GetAsync("/api/greeting/history", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        using var document = JsonDocument.Parse(body);
        return document.RootElement.Clone();
    }
}
