// 2013 project: none.
// V2 origin: added by the 2012-2016 -> C# 14 / .NET 10 reconciliation.
// Documentation: NEW TESTAMENT MODERN SOLID PRINCIPLES 2026.txt.

namespace CSOOP26.DI.CompositionRoot;

internal interface IClock
{
    DateTimeOffset UtcNow { get; }
}

internal sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}

internal interface IPaymentGateway
{
    void Charge(decimal amount);
}

internal sealed class ConsolePaymentGateway : IPaymentGateway
{
    public void Charge(decimal amount) => Console.WriteLine($"charged {amount:C}");
}

internal sealed class CheckoutService
{
    private readonly IPaymentGateway _gateway;
    private readonly IClock _clock;

    public CheckoutService(IPaymentGateway gateway, IClock clock)
    {
        _gateway = gateway;
        _clock = clock;
    }

    public void Checkout(decimal amount)
    {
        Console.WriteLine($"checkout started at {_clock.UtcNow:O}");
        _gateway.Charge(amount);
    }
}

internal static class CompositionRoot
{
    public static CheckoutService BuildApplication()
    {
        IClock clock = new SystemClock();
        IPaymentGateway gateway = new ConsolePaymentGateway();

        return new CheckoutService(gateway, clock);
    }
}

internal static class Program
{
    private static void Main()
    {
        var application = CompositionRoot.BuildApplication();
        application.Checkout(125m);

        Console.WriteLine("The concrete graph is assembled at the application boundary.");
        Console.WriteLine("CheckoutService receives explicit contracts and never asks a global registry for them.");
    }
}
