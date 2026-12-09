using System.Net;
using System.Text.Json;
using BrigadeB9Proba.Greetings;

namespace BrigadeB9Proba.Tests;

// Check that the count endpoint reports how many greetings were served since the program started.
public class GreetingCountTests
{
    [Fact]
    [Trait("ac", "AC-007-01")]
    public async Task The_count_endpoint_returns_the_number_of_greetings_served()
    {
        using var fresh = new GreetingApi(15);
        Assert.Equal(0, await GetCountAsync(fresh));

        using var three = new GreetingApi(15);
        await three.GetTextAsync("name=Anna");
        await three.GetTextAsync("name=Anna&lang=hu");
        await three.GetTextAsync("");
        Assert.Equal(3, await GetCountAsync(three));

        using var rejected = new GreetingApi(15);
        await rejected.GetTextAsync("name=Anna");
        using var client = rejected.CreateClient();
        using var tooLong = await client.GetAsync(
            "/api/greeting?name=" + new string('a', 41), TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, tooLong.StatusCode);
        Assert.Equal(1, await GetCountAsync(rejected));
        Assert.Equal(1, await GetCountAsync(rejected));
    }

    [Fact]
    [Trait("ac", "AC-007-02")]
    public async Task The_count_is_exact_when_greetings_are_served_in_parallel()
    {
        using var api = new GreetingApi(15);
        using var client = api.CreateClient();
        var responses = await Task.WhenAll(Enumerable.Range(0, 100).Select(_ =>
            client.GetAsync("/api/greeting?name=Anna", TestContext.Current.CancellationToken)));
        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            response.Dispose();
        }
        Assert.Equal(100, await GetCountAsync(api));

        var service = new GreetingService(TimeProvider.System);
        Parallel.For(0, 10000, _ => service.For("Anna"));
        Assert.Equal(10000, service.Served);
    }

    static async Task<long> GetCountAsync(GreetingApi api)
    {
        using var client = api.CreateClient();
        using var response = await client.GetAsync("/api/greeting/count", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        using var document = JsonDocument.Parse(body);
        var property = Assert.Single(document.RootElement.EnumerateObject());
        Assert.Equal("count", property.Name);
        return property.Value.GetInt64();
    }
}
