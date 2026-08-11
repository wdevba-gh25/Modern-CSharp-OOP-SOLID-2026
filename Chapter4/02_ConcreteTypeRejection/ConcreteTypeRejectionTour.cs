using InterfaceJourneyApp.Shared;
using InterfaceJourneyApp.SimilarPublicSurfaces;

namespace InterfaceJourneyApp.ConcreteTypeRejection;

// Demonstrates that similar members do not make different types interchangeable.
internal static class ConcreteTypeRejectionTour
{
    public static void Run()
    {
        TourHeader.Show("2", "THE EXCHANGE ATTEMPT IS REJECTED");

        MemoryContainerNoContract memory = new();
        ConcreteOnlyProcessor.Process(memory);

        FileContainerNoContract file = new();

        // DOES NOT COMPILE:
        // ConcreteOnlyProcessor.Process(file);

        file.Cleanup();

        Console.WriteLine();
        Console.WriteLine("The parameter expects MemoryContainerNoContract.");
        Console.WriteLine("FileContainerNoContract is another type, even when its methods look similar.");
    }
}
