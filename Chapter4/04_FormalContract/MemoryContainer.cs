namespace InterfaceJourneyApp.FormalContract;

// IContainer implementation backed by an in-memory array.
public sealed class MemoryContainer : IContainer
{
    private readonly int[] _items = new int[8];
    private int _count;

    public void Put(int value)
    {
        if (_count == _items.Length)
        {
            throw new InvalidOperationException("The memory container is full.");
        }

        _items[_count] = value;
        _count++;
    }

    public int Remove()
    {
        if (_count == 0)
        {
            throw new InvalidOperationException("The memory container is empty.");
        }

        _count--;
        return _items[_count];
    }

    // Additional member of the concrete class.
    // It does not belong to IContainer.
    public string MemorySummary()
    {
        return $"Memory items currently stored: {_count}";
    }
}
