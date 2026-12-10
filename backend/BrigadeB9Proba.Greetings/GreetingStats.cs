namespace BrigadeB9Proba.Greetings;

// Statistics about the greetings served: the number served on the current local day, the number per language code and the most often greeted names.
public sealed record GreetingStats(long Today, IReadOnlyDictionary<string, long> ByLanguage, IReadOnlyList<NameCount> TopNames);
