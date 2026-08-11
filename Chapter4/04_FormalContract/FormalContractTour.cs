using InterfaceJourneyApp.Shared;

namespace InterfaceJourneyApp.FormalContract;

// Demonstrates that two concrete classes can declare and satisfy the same
// nominal contract without yet using an IContainer-typed variable.
internal static class FormalContractTour
{
    public static void Run()
    {
        TourHeader.Show("4", "WE DECLARE A FORMAL CONTRACT");

        MemoryContainer memory = new();
        FileContainer file = new();

        // When building the project, the compiler verified that both classes
        // provide Put(int) and Remove() with signatures compatible with IContainer.
        memory.Put(10);
        file.Put(20);

        Console.WriteLine($"MemoryContainer.Remove(): {memory.Remove()}");
        Console.WriteLine($"FileContainer.Remove():   {file.Remove()}");
        Console.WriteLine("Both classes explicitly name IContainer after the colon.");
        Console.WriteLine("The common relation is nominal and compiler-checked.");

        file.Cleanup();
    }
}
