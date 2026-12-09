using BrigadeB9Proba.Common;

namespace BrigadeB9Proba.Greetings;

// Use the morning greeting before 10 a.m. local time, in the caller's language when it is known.
public sealed class GreetingService(TimeProvider time)
{
    static readonly Dictionary<string, (string Morning, string Daytime, string DefaultName)> Phrases =
        new(StringComparer.InvariantCultureIgnoreCase)
        {
            ["hu"] = ("Jó reggelt", "Szia", "világ"),
            ["de"] = ("Guten Morgen", "Hallo", "Welt"),
        };

    public Greeting For(string? name, string? lang = null)
    {
        var (morning, daytime, defaultName) = lang is not null && Phrases.TryGetValue(lang, out var phrases)
            ? phrases
            : ("Good morning", "Hello", "world");
        var phrase = time.GetLocalNow().Hour < 10 ? morning : daytime;
        return new($"{phrase}, {Names.Normalize(name, defaultName)}!");
    }
}
