using InterfaceJourneyApp.FormalContract;

namespace InterfaceJourneyApp.InterfaceReferenceAndDispatch;

// The parameter depends on the IContainer contract, not on a concrete implementation.
internal static class ContainerProcessor
{
    public static void Process(IContainer container, string label)
    {
        Console.WriteLine();
        Console.WriteLine($"Processing through IContainer: {label}");
        Console.WriteLine("Static parameter type: IContainer");
        Console.WriteLine($"Runtime object type:   {container.GetType().Name}");

        container.Put(100);
        container.Put(200);

        Console.WriteLine($"Removed through the contract: {container.Remove()}");
    }
}
