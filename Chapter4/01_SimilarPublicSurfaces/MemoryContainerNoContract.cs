namespace InterfaceJourneyApp.SimilarPublicSurfaces;

// First implementation: stores values in an in-memory array.
// It still does NOT declare a formal C# interface.
public sealed class MemoryContainerNoContract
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

    public string DescribeStorage()
    {
        return "fixed array in memory";
    }
}
