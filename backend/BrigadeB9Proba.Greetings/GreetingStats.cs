namespace BrigadeB9Proba.Greetings;

// Statistics about the greetings served: the number served on the current local day and the number per language code.
public sealed record GreetingStats(long Today, IReadOnlyDictionary<string, long> ByLanguage);
