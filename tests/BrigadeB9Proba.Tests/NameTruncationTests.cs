namespace BrigadeB9Proba.Tests;

// Check that names of at most 20 characters after trimming are greeted without shortening.
public class NameTruncationTests
{
    public static TheoryData<int, string, string> ShortNames => new()
    {
        { 15, "name=Maximilianus%20Augusti", "Hello, Maximilianus Augusti!" },
        { 15, "name=" + new string('a', 20), "Hello, A" + new string('a', 19) + "!" },
        { 8, "name=%20%20Maximilianus%20Augusti%20%20&lang=hu", "Jó reggelt, Maximilianus Augusti!" },
        { 20, "name=Anna&lang=de", "Hallo, Anna!" },
    };

    [Theory]
    [Trait("ac", "AC-020-02")]
    [MemberData(nameof(ShortNames))]
    public async Task Name_of_20_characters_or_fewer_is_greeted_unchanged(int hour, string query, string expected)
    {
        using var api = new GreetingApi(hour);

        Assert.Equal(expected, await api.GetTextAsync(query));
    }
}
