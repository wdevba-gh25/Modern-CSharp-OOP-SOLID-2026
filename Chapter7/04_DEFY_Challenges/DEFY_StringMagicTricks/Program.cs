// 2013 project: none. This DEFY challenge is independent of the Java-to-C# translation.
// Modernization: character reversal and word-order reversal remain separate responsibilities.

namespace DEFY.StringMagicTricks;

internal static class StringMagic
{
    public static string ReverseCharacters(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return string.Create(value.Length, value, static (destination, source) =>
            {
                for (var index = 0; index < source.Length; index++)
                destination[index] = source[source.Length - 1 - index];
            });
    }

    public static string ReverseWordOrder(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return string.Join(' ', value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Reverse());
    }
}

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine(StringMagic.ReverseCharacters("Hello"));
        Console.WriteLine(StringMagic.ReverseWordOrder("modern C sharp fundamentals"));
    }
}
