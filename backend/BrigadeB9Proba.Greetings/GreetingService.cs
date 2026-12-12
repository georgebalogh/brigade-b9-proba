using BrigadeB9Proba.Common;

namespace BrigadeB9Proba.Greetings;

// Use the morning greeting before 10 a.m. and the evening greeting from 6 p.m. local time, in the caller's language when it is known.
public sealed class GreetingService(TimeProvider time)
{
    static readonly Dictionary<string, (string Morning, string Daytime, string Evening, string DefaultName)> Phrases =
        new(StringComparer.InvariantCultureIgnoreCase)
        {
            ["hu"] = ("Jó reggelt", "Szia", "Szia", "világ"),
            ["de"] = ("Guten Morgen", "Hallo", "Hallo", "Welt"),
            ["fr"] = ("Bonjour", "Bonjour", "Bonsoir", "monde"),
            ["es"] = ("Hola", "Hola", "Hola", "world"),
            ["it"] = ("Buongiorno", "Buongiorno", "Buonasera", "mondo"),
            ["nl"] = ("Hoi", "Hoi", "Hoi", "world"),
        };

    long served;

    // The number of greetings served by this instance since the program started.
    public long Served => Interlocked.Read(ref served);

    public Greeting For(string? name, string? lang = null)
    {
        Interlocked.Increment(ref served);
        var (morning, daytime, evening, defaultName) = lang is not null && Phrases.TryGetValue(lang, out var phrases)
            ? phrases
            : ("Good morning", "Hello", "Good evening", "world");
        var hour = time.GetLocalNow().Hour;
        var phrase = hour < 10 ? morning : hour < 18 ? daytime : evening;
        return new($"{phrase}, {Names.Normalize(name, defaultName)}!");
    }
}
