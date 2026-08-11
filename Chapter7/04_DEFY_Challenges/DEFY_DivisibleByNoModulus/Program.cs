// 2013 project: none. This DEFY challenge is independent of the Java-to-C# translation.
// Modernization: repeated subtraction preserves the no-modulus constraint and handles negative values safely.

namespace DEFY.DivisibleByNoModulus;

internal static class Divisibility
{
    public static bool IsDivisible(int value, int divisor)
    {
        if (divisor == 0) throw new DivideByZeroException();
        long remaining = Math.Abs((long)value);
        long step = Math.Abs((long)divisor);
        while (remaining >= step) remaining -= step;
        return remaining == 0;
    }
}

internal static class Program
{
    private static void Main()
    {
        foreach (var value in new[] { 22, 23, -44, 0 })
        {
            Console.WriteLine($"{value} divisible by 11: {Divisibility.IsDivisible(value, 11)}");
        }
    }
}
