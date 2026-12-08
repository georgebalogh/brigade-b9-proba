using BrigadeB9Proba.Common;

namespace BrigadeB9Proba.Greetings;

// Use the morning greeting before 10 a.m. local time.
public sealed class GreetingService(TimeProvider time)
{
    public Greeting For(string? name) =>
        new(time.GetLocalNow().Hour < 10 ? $"Good morning, {Names.Normalize(name)}!" : $"Hello, {Names.Normalize(name)}!");
}
