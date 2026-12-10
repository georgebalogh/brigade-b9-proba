using BrigadeB9Proba.Common;

namespace BrigadeB9Proba.Greetings;

// Use the morning greeting before 10 a.m. and the evening greeting from 6 p.m. local time, in the caller's language when it is known.
public sealed class GreetingService(TimeProvider time)
{
    static readonly Dictionary<string, (string Code, string Morning, string Daytime, string Evening, string DefaultName)> Phrases =
        new(StringComparer.InvariantCultureIgnoreCase)
        {
            ["hu"] = ("hu", "Jó reggelt", "Szia", "Szia", "világ"),
            ["de"] = ("de", "Guten Morgen", "Hallo", "Hallo", "Welt"),
        };

    readonly Lock gate = new();
    readonly Dictionary<string, long> byLanguage = new(StringComparer.Ordinal);
    readonly Dictionary<string, long> names = new(StringComparer.Ordinal);
    long served;
    DateOnly countedDay;
    long today;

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
        lock (gate)
        {
            var day = DateOnly.FromDateTime(now.DateTime);
            if (day != countedDay)
            {
                countedDay = day;
                today = 0;
            }
            today++;
            byLanguage[code] = byLanguage.GetValueOrDefault(code) + 1;
            if (!string.IsNullOrWhiteSpace(name))
            {
                names[normalized] = names.GetValueOrDefault(normalized) + 1;
            }
        }
        var hour = now.Hour;
        var phrase = hour < 10 ? morning : hour < 18 ? daytime : evening;
        return new($"{phrase}, {normalized}!");
    }

    // The statistics of the greetings served on the current local day, per language and the five most often greeted names since the program started.
    public GreetingStats Stats()
    {
        var day = DateOnly.FromDateTime(time.GetLocalNow().DateTime);
        lock (gate)
        {
            return new GreetingStats(
                day == countedDay ? today : 0,
                new Dictionary<string, long>(byLanguage, StringComparer.Ordinal),
                names
                    .OrderByDescending(n => n.Value)
                    .ThenBy(n => n.Key, StringComparer.InvariantCulture)
                    .Take(5)
                    .Select(n => new NameCount(n.Key, n.Value))
                    .ToList());
        }
    }
}
