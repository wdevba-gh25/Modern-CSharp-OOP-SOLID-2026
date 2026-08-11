using GenericInterfacesApp.Shared;

namespace GenericInterfacesApp.RepeatedAlgorithms;

internal static class RepeatedAlgorithmsTour
{
    public static void Run()
    {
        TourHeader.Print("6.1", "Repeated algorithms and the loss caused by object");

        NonGenericDisplay.ShowInt(10);
        NonGenericDisplay.ShowString("ten");

        object boxedResult = NonGenericDisplay.EchoObject(20);

        // A cast is required because the method returned object, not int.
        int number = (int)boxedResult;
        Console.WriteLine($"Recovered with cast: {number}");

        Console.WriteLine("Observe: the algorithm is duplicated, or type information is degraded to object.");
    }
}
