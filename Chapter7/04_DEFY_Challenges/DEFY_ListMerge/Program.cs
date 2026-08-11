// 2013 project: none. This DEFY challenge is independent of the Java-to-C# translation.
// Modernization: deterministic generic merge; no database dependency is required.

namespace DEFY.ListMerge;

internal static class ListMerger
{
    public static IReadOnlyList<T> MergeDistinct<T>(IEnumerable<T> first, IEnumerable<T> second, IEqualityComparer<T>? comparer = null)
    {
        var seen = new HashSet<T>(comparer);
        var result = new List<T>();
        foreach (var item in first.Concat(second))
        {
            if (seen.Add(item)) result.Add(item);
        }
        return result;
    }
}

internal static class Program
{
    private static void Main()
    {
        var merged = ListMerger.MergeDistinct([1, 2, 3, 3], [3, 4, 5]);
        Console.WriteLine(string.Join(", ", merged));
    }
}
