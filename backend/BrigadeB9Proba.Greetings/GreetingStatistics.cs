namespace BrigadeB9Proba.Greetings;

// Keeps the statistics of the served greetings: the number of greetings on the current local day.
public sealed class GreetingStatistics(TimeProvider time)
{
    readonly Lock gate = new();
    DateOnly countedDay;
    long today;

    // Counts one greeting served on the given local day; a new day starts the count again.
    public void Record(DateOnly day)
    {
        lock (gate)
        {
            if (day != countedDay)
            {
                countedDay = day;
                today = 0;
            }
            today++;
        }
    }

    // The number of greetings served on the current local day.
    public long Today()
    {
        var day = DateOnly.FromDateTime(time.GetLocalNow().DateTime);
        lock (gate)
        {
            return day == countedDay ? today : 0;
        }
    }
}
