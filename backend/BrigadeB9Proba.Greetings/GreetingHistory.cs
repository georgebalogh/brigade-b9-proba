namespace BrigadeB9Proba.Greetings;

// Keep the most recent greetings in memory, dropping the oldest once the history is full.
public sealed class GreetingHistory
{
    // The number of greetings kept, so memory and reading cost stay bounded.
    const int Size = 10;

    readonly Lock gate = new();
    readonly Queue<GreetingHistoryEntry> entries = new(Size);

    public void Add(GreetingHistoryEntry entry)
    {
        lock (gate)
        {
            if (entries.Count == Size)
            {
                entries.Dequeue();
            }

            entries.Enqueue(entry);
        }
    }

    // The stored greetings, newest first.
    public IReadOnlyList<GreetingHistoryEntry> Latest()
    {
        lock (gate)
        {
            return entries.Reverse().ToList();
        }
    }
}
