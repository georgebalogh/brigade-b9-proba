using BrigadeB9Proba.Common;

namespace BrigadeB9Proba.Greetings;

// Use the morning greeting before 10 a.m. and the evening greeting from 6 p.m. local time, in the caller's language when it is known.
public sealed class GreetingService(TimeProvider time, GreetingStatistics statistics, GreetingHistory history)
{
    public GreetingService(TimeProvider time) : this(time, new GreetingStatistics(time), new GreetingHistory()) { }

    static readonly Dictionary<string, (string Code, string Morning, string Daytime, string Evening, string DefaultName)> Phrases =
        new(StringComparer.InvariantCultureIgnoreCase)
        {
            ["hu"] = ("hu", "Jó reggelt", "Szia", "Szia", "világ"),
            ["de"] = ("de", "Guten Morgen", "Hallo", "Hallo", "Welt"),
        };

    const string English = "en";

    // The supported language codes in alphabetical order: those of the phrase table plus the English fallback.
    public static IReadOnlyList<string> Languages { get; } =
        Phrases.Values.Select(p => p.Code).Append(English).Order(StringComparer.Ordinal).ToArray();

    long served;

    // The number of greetings served by this instance since the program started.
    public long Served => Interlocked.Read(ref served);

    public Greeting For(string? name, string? lang = null)
    {
        Interlocked.Increment(ref served);
        var now = time.GetLocalNow();
        var (code, morning, daytime, evening, defaultName) = lang is not null && Phrases.TryGetValue(lang, out var phrases)
            ? phrases
            : (English, "Good morning", "Hello", "Good evening", "world");
        var normalized = Names.Normalize(name, defaultName);
        statistics.Record(DateOnly.FromDateTime(now.DateTime), code, string.IsNullOrWhiteSpace(name) ? null : normalized);
        history.Add(new GreetingHistoryEntry(normalized, code, now));
        var hour = now.Hour;
        var phrase = hour < 10 ? morning : hour < 18 ? daytime : evening;
        return new($"{phrase}, {Names.Shorten(normalized)}!");
    }
}
