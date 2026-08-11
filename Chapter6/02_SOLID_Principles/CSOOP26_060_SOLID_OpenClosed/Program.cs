// 2013 project: none.
// V2 origin: added by the 2012-2016 -> C# 14 / .NET 10 reconciliation.
// Documentation: NEW TESTAMENT MODERN SOLID PRINCIPLES 2026.txt.

namespace CSOOP26.SOLID.OpenClosed;

internal enum CustomerKind
{
    Regular,
    Vip,
    Employee
}

internal sealed class LegacyPriceCalculator
{
    public decimal Calculate(decimal total, CustomerKind kind)
        => kind switch
        {
            CustomerKind.Regular => total,
            CustomerKind.Vip => total * 0.80m,
            CustomerKind.Employee => total * 0.70m,
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
}

internal interface IDiscountStrategy
{
    decimal Apply(decimal total);
}

internal sealed class NoDiscount : IDiscountStrategy
{
    public decimal Apply(decimal total) => total;
}

internal sealed class VipDiscount : IDiscountStrategy
{
    public decimal Apply(decimal total) => total * 0.80m;
}

internal sealed class PriceCalculator
{
    private readonly IDiscountStrategy _strategy;

    public PriceCalculator(IDiscountStrategy strategy) => _strategy = strategy;

    public decimal Calculate(decimal total) => _strategy.Apply(total);
}

internal sealed class DelegatePriceCalculator
{
    private readonly Func<decimal, decimal> _strategy;

    public DelegatePriceCalculator(Func<decimal, decimal> strategy)
        => _strategy = strategy;

    public decimal Calculate(decimal total) => _strategy(total);
}

internal static class Program
{
    private static void Main()
    {
        const decimal total = 100m;

        Console.WriteLine($"legacy VIP={new LegacyPriceCalculator().Calculate(total, CustomerKind.Vip)}");
        Console.WriteLine($"interface Strategy VIP={new PriceCalculator(new VipDiscount()).Calculate(total)}");

        var seasonal = new DelegatePriceCalculator(value => value * 0.90m);
        Console.WriteLine($"delegate Strategy seasonal={seasonal.Calculate(total)}");

        Console.WriteLine("OCP stabilizes a chosen axis of change; it doesn't prohibit future refactoring.");
        Console.WriteLine("Strategy is a design pattern; interface and delegate are C# implementation tools.");
    }
}
