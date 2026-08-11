using InterfaceJourneyApp.FormalContract;
using InterfaceJourneyApp.Shared;

namespace InterfaceJourneyApp.InterfaceReferenceAndDispatch;

// Defines and demonstrates the difference between:
// - static type of a variable;
// - reference stored in that variable;
// - runtime type of the object;
// - implementation selected through interface dispatch.
internal static class InterfaceReferenceAndDispatchTour
{
    public static void Run()
    {
        TourHeader.Show("5", "STATIC TYPE, REFERENCE, RUNTIME OBJECT, AND DISPATCH");

        MemoryContainer memory = new();

        // MemoryContainer is the static type of memory.
        // IContainer is the static type of container.
        // The assignment copies the reference: it neither creates nor copies the object.
        IContainer container = memory;

        Console.WriteLine("Static type of memory:    MemoryContainer");
        Console.WriteLine("Static type of container: IContainer");
        Console.WriteLine($"Runtime object type:      {container.GetType().Name}");
        Console.WriteLine($"Same object reference:    {object.ReferenceEquals(memory, container)}");

        // The compiler accepts Put because it belongs to the static type IContainer.
        // At runtime, MemoryContainer.Put executes because that is the actual object.
        container.Put(10);
        container.Put(20);
        Console.WriteLine($"Removed through IContainer: {container.Remove()}");

        // DOES NOT COMPILE: MemorySummary exists on MemoryContainer, but not on IContainer.
        // container.MemorySummary();
        Console.WriteLine(memory.MemorySummary());

        FileContainer file = new();

        // The static type of container remains IContainer.
        // Only the object reached through the reference changes.
        container = file;

        Console.WriteLine();
        Console.WriteLine("After assigning a FileContainer reference:");
        Console.WriteLine("Static type of container: IContainer");
        Console.WriteLine($"Runtime object type:      {container.GetType().Name}");

        ContainerProcessor.Process(container, "file implementation");
        file.Cleanup();
    }
}
