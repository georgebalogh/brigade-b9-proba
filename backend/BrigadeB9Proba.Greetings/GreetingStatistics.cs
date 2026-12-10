namespace BrigadeB9Proba.Greetings;

// Keeps the statistics of the served greetings: the number of greetings on the current local day, per language and per greeted name since the program started.
public sealed class GreetingStatistics(TimeProvider time)
{
    // The overview lists at most this many of the most often greeted names (owner decision D-020).
    const int TopNamesCount = 5;

    readonly Lock gate = new();
    readonly Dictionary<string, long> byLanguage = new(StringComparer.Ordinal);
    readonly Dictionary<string, long> names = new(StringComparer.Ordinal);
    DateOnly countedDay;
    long today;

    // Counts one greeting served on the given local day in the given language, and the greeted name when the caller gave one; a later day starts the day count again, and a greeting of an earlier day recorded late leaves the day count unchanged.
    public void Record(DateOnly day, string code, string? greetedName)
    {
        lock (gate)
        {
            if (day > countedDay)
            {
                countedDay = day;
                today = 0;
            }
            if (day == countedDay)
            {
                today++;
            }
            byLanguage[code] = byLanguage.GetValueOrDefault(code) + 1;
            if (greetedName is not null)
            {
                names[greetedName] = names.GetValueOrDefault(greetedName) + 1;
            }
        }
    }

    // The statistics of the greetings served on the current local day, per language and the five most often greeted names since the program started, read together.
    public GreetingStats Snapshot()
    {
        var day = DateOnly.FromDateTime(time.GetLocalNow().DateTime);
        lock (gate)
        {
            var topNames = names
                .OrderByDescending(n => n.Value)
                .ThenBy(n => n.Key, StringComparer.InvariantCulture)
                .Take(TopNamesCount)
                .Select(n => new NameCount(n.Key, n.Value))
                .ToList();
            return new(day == countedDay ? today : 0, new Dictionary<string, long>(byLanguage, StringComparer.Ordinal), topNames);
        }
    }
}
