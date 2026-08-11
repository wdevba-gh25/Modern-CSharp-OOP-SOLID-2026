namespace InterfaceJourneyApp.AccidentalMatch;

// This version demonstrates why matching public surfaces
// can disappear when a concrete class evolves.
public sealed class MemoryContainerWithExtraOperation
{
    private readonly int[] _items = new int[8];
    private int _count;

    public void Put(int value)
    {
        _items[_count] = value;
        _count++;
    }

    public int Remove()
    {
        _count--;
        return _items[_count];
    }

    public int CountItems()
    {
        return _count;
    }
}
