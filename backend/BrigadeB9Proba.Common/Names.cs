namespace BrigadeB9Proba.Common;

// Return the default name for a greeting when the supplied name is empty.
public static class Names
{
    public const int MaxLength = 40;

    // A name is too long when it exceeds MaxLength after trimming; empty names never are.
    public static bool IsTooLong(string? name) => name?.Trim().Length > MaxLength;

    public static string Normalize(string? name) => Normalize(name, "world");

    public static string Normalize(string? name, string defaultName) =>
        string.IsNullOrWhiteSpace(name) ? defaultName : name.Trim();
}
