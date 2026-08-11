using GenericInterfacesApp.Shared;

namespace GenericInterfacesApp.GenericMethod;

internal static class GenericMethodTour
{
    public static void Run()
    {
        TourHeader.Print("6.3", "Generic methods, type arguments and inference");

        int explicitNumber = GenericAlgorithms.Echo<int>(10);
        string explicitText = GenericAlgorithms.Echo<string>("hello");

        // The compiler infers T from each argument.
        int inferredNumber = GenericAlgorithms.Echo(20);
        string inferredText = GenericAlgorithms.Echo("world");

        Console.WriteLine($"Explicit: {explicitNumber}, {explicitText}");
        Console.WriteLine($"Inferred: {inferredNumber}, {inferredText}");

        GenericAlgorithms.Show(42);
        GenericAlgorithms.Show("forty-two");
    }
}
