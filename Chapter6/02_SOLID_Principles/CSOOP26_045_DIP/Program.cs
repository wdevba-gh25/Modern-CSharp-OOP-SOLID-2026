// Original 2013 project: ED2_SOLID_DIP.
// V2 bridge: DIP is a principle; DI is a technique; IoC is broader; Service Locator hides dependencies.
// CONTINUE: CSOOP26_064_DI_InjectionMethods and CSOOP26_065_DI_CompositionRoot.

namespace CSOOP26.SOLID.DependencyInversion;

internal interface IAddressFormatter
{
    string Format(string street, string city);
}

internal sealed class StandardAddressFormatter : IAddressFormatter
{
    public string Format(string street, string city) => $"{street}, {city}";
}

internal sealed class TightlyCoupledCustomer
{
    private readonly StandardAddressFormatter _formatter = new StandardAddressFormatter();

    public string DescribeAddress(string street, string city)
        => _formatter.Format(street, city);
}

internal sealed class Customer
{
    private readonly IAddressFormatter _formatter;

    public Customer(IAddressFormatter formatter)
        => _formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));

    public string DescribeAddress(string street, string city)
        => _formatter.Format(street, city);
}

internal static class ServiceLocator
{
    public static IAddressFormatter ResolveFormatter() => new StandardAddressFormatter();
}

internal sealed class LegacyLocatedCustomer
{
    public string DescribeAddress(string street, string city)
    {
        var formatter = ServiceLocator.ResolveFormatter();
        return formatter.Format(street, city);
    }
}

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("Customer ---> StandardAddressFormatter (direct construction with new)");
        var tightlyCoupled = new TightlyCoupledCustomer();
        Console.WriteLine(tightlyCoupled.DescribeAddress("1534 Las Heras", "Buenos Aires"));

        Console.WriteLine("\nComposition Root ---> Customer ---> IAddressFormatter");
        IAddressFormatter formatter = new StandardAddressFormatter();
        var injected = new Customer(formatter);
        Console.WriteLine(injected.DescribeAddress("1534 Las Heras", "Buenos Aires"));

        Console.WriteLine("\nService Locator anti-pattern contrast");
        var located = new LegacyLocatedCustomer();
        Console.WriteLine(located.DescribeAddress("1534 Las Heras", "Buenos Aires"));

        Console.WriteLine("Constructor injection exposes the required dependency.");
        Console.WriteLine("Service Locator compiles, but conceals the true requirement inside the class.");
    }
}
