using InterfaceJourneyApp.Shared;

namespace InterfaceJourneyApp.SimilarPublicSurfaces;

// Runs two classes without a contract to observe that they expose similar operations.
internal static class SimilarPublicSurfacesTour
{
    public static void Run()
    {
        TourHeader.Show("1", "TWO CLASSES WITH SIMILAR PUBLIC SURFACES");

        MemoryContainerNoContract memory = new();
        FileContainerNoContract file = new();

        memory.Put(10);
        file.Put(10);

        Console.WriteLine($"Memory implementation: {memory.DescribeStorage()}");
        Console.WriteLine($"File implementation:   {file.DescribeStorage()}");
        Console.WriteLine($"Memory Remove(): {memory.Remove()}");
        Console.WriteLine($"File Remove():   {file.Remove()}");

        file.Cleanup();

        Console.WriteLine();
        Console.WriteLine("Observation: both classes expose Put(int) and Remove().");
        Console.WriteLine("Question: does that similarity make their objects interchangeable?");
    }
}
