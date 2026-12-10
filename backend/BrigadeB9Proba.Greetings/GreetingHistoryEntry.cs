namespace BrigadeB9Proba.Greetings;

// One served greeting: the name as greeted, the resolved language code and the local time.
public sealed record GreetingHistoryEntry(string Name, string Language, DateTimeOffset Timestamp);
