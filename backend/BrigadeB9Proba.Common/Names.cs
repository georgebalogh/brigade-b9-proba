namespace BrigadeB9Proba.Common;

// Return the default name for a greeting when the supplied name is empty.
public static class Names
{
    public const int MaxLength = 40;

    // A name is too long when it exceeds MaxLength after trimming; empty names never are.
    public static bool IsTooLong(string? name) => name?.Trim().Length > MaxLength;

    public static string Normalize(string? name) => Normalize(name, "world");

    // A supplied name is trimmed and its first character capitalized; the default name is returned unchanged.
    public static string Normalize(string? name, string defaultName) =>
        string.IsNullOrWhiteSpace(name) ? defaultName : Capitalize(name.Trim());

    public const int DisplayLength = 20;

    // A name longer than DisplayLength is cut to its first DisplayLength characters followed by "…",
    // keeping a surrogate pair at the cut whole.
    public static string Shorten(string name)
    {
        if (name.Length <= DisplayLength)
            return name;
        var length = char.IsHighSurrogate(name[DisplayLength - 1]) ? DisplayLength + 1 : DisplayLength;
        return name[..length] + "…";
    }

    static string Capitalize(string name) => char.ToUpperInvariant(name[0]) + name[1..];
}
