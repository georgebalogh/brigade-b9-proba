using BrigadeB9Proba.Common;

namespace BrigadeB9Proba.Greetings;

// Use the morning greeting before 10 a.m. and the evening greeting from 6 p.m. local time, in the caller's language when it is known.
public sealed class GreetingService(TimeProvider time, GreetingStatistics statistics)
{
    public GreetingService(TimeProvider time) : this(time, new GreetingStatistics(time)) { }

    static readonly Dictionary<string, (string Code, string Morning, string Daytime, string Evening, string DefaultName)> Phrases =
        new(StringComparer.InvariantCultureIgnoreCase)
        {
            ["hu"] = ("hu", "Jó reggelt", "Szia", "Szia", "világ"),
            ["de"] = ("de", "Guten Morgen", "Hallo", "Hallo", "Welt"),
        };

    long served;

    // The number of greetings served by this instance since the program started.
    public long Served => Interlocked.Read(ref served);

    public Greeting For(string? name, string? lang = null)
    {
        Interlocked.Increment(ref served);
        var now = time.GetLocalNow();
        var (code, morning, daytime, evening, defaultName) = lang is not null && Phrases.TryGetValue(lang, out var phrases)
            ? phrases
            : ("en", "Good morning", "Hello", "Good evening", "world");
        var normalized = Names.Normalize(name, defaultName);
        statistics.Record(DateOnly.FromDateTime(now.DateTime), code, string.IsNullOrWhiteSpace(name) ? null : normalized);
        var hour = now.Hour;
        var phrase = hour < 10 ? morning : hour < 18 ? daytime : evening;
        return new($"{phrase}, {normalized}!");
    }

    // The statistics of the greetings served on the current local day, per language and the five most often greeted names since the program started.
    public GreetingStats Stats() => new(statistics.Today(), statistics.ByLanguage(), statistics.TopNames());
}
