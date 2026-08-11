using GenericInterfacesApp.Shared;

namespace GenericInterfacesApp.GenericInterface;

internal static class GenericInterfaceTour
{
    public static void Run()
    {
        TourHeader.Print("6.10", "A generic interface makes the value type part of the contract");

        // The type argument Temperature is part of the interface contract.
        IValueFormatter<Temperature> formatter = new TemperatureFormatter();
        Temperature current = new(23.5m);

        Console.WriteLine(formatter.Format(current));
        Console.WriteLine($"Static contract: {typeof(IValueFormatter<Temperature>).Name}");
        Console.WriteLine($"Runtime formatter: {formatter.GetType().Name}");
    }
}
