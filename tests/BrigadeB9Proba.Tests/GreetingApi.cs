using System.Net.Http.Json;
using BrigadeB9Proba.Greetings;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BrigadeB9Proba.Tests;

// Call the real greeting endpoint with the clock fixed at the chosen hour.
public sealed class GreetingApi(int hour) : WebApplicationFactory<Program>
{
    readonly FixedTime time = new(hour);

    public async Task<string> GetTextAsync(string query)
    {
        using var client = CreateClient();
        var greeting = await client.GetFromJsonAsync<Greeting>(
            $"/api/greeting?{query}", TestContext.Current.CancellationToken);
        Assert.NotNull(greeting);
        return greeting.Text;
    }

    // Move the clock of the running test host forward, for example past midnight.
    public void Advance(TimeSpan by) => time.Advance(by);

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(time);
        });

    // Fix the time zone to UTC so results are independent of the host.
    sealed class FixedTime(int hour) : TimeProvider
    {
        DateTimeOffset now = new(2026, 10, 17, hour, 0, 0, TimeSpan.Zero);

        public void Advance(TimeSpan by) => now += by;

        public override DateTimeOffset GetUtcNow() => now;

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }
}
