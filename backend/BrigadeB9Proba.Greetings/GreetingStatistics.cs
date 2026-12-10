namespace BrigadeB9Proba.Greetings;

// Keeps the statistics of the served greetings: the number of greetings on the current local day, per language and per greeted name since the program started.
public sealed class GreetingStatistics(TimeProvider time)
{
    readonly Lock gate = new();
    readonly Dictionary<string, long> byLanguage = new(StringComparer.Ordinal);
    readonly Dictionary<string, long> names = new(StringComparer.Ordinal);
    DateOnly countedDay;
    long today;

    // Counts one greeting served on the given local day in the given language, and the greeted name when the caller gave one; a new day starts the day count again.
    public void Record(DateOnly day, string code, string? greetedName)
    {
        lock (gate)
        {
            if (day != countedDay)
            {
                countedDay = day;
                today = 0;
            }
            today++;
            byLanguage[code] = byLanguage.GetValueOrDefault(code) + 1;
            if (greetedName is not null)
            {
                names[greetedName] = names.GetValueOrDefault(greetedName) + 1;
            }
        }
    }

    // The five most often greeted names since the program started, by count and then by name.
    public IReadOnlyList<NameCount> TopNames()
    {
        lock (gate)
        {
            return names
                .OrderByDescending(n => n.Value)
                .ThenBy(n => n.Key, StringComparer.InvariantCulture)
                .Take(5)
                .Select(n => new NameCount(n.Key, n.Value))
                .ToList();
        }
    }

    // The number of greetings served per language code since the program started.
    public IReadOnlyDictionary<string, long> ByLanguage()
    {
        lock (gate)
        {
            return new Dictionary<string, long>(byLanguage, StringComparer.Ordinal);
        }
    }

    // The number of greetings served on the current local day.
    public long Today()
    {
        var day = DateOnly.FromDateTime(time.GetLocalNow().DateTime);
        lock (gate)
        {
            return day == countedDay ? today : 0;
        }
    }
}
