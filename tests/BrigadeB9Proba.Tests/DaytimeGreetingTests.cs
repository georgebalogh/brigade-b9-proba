namespace BrigadeB9Proba.Tests;

// Check that the English greeting stays "Hello" from 10:00 up to the last daytime hour, 17:00-17:59.
public class DaytimeGreetingTests
{
    [Theory]
    [Trait("ac", "AC-005-02")]
    [InlineData(10, "name=Anna", "Hello, Anna!")]
    [InlineData(17, "name=Anna", "Hello, Anna!")]
    [InlineData(17, "name=Anna&lang=xx", "Hello, Anna!")]
    public async Task English_greeting_stays_hello_between_10_and_18(int hour, string query, string expected)
    {
        using var api = new GreetingApi(hour);

        Assert.Equal(expected, await api.GetTextAsync(query));
    }
}
