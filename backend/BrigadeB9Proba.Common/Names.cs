namespace BrigadeB9Proba.Common;

// Return the default name for a greeting when the supplied name is empty.
public static class Names
{
    public static string Normalize(string? name) => string.IsNullOrWhiteSpace(name) ? "world" : name.Trim();
}
