using InterfaceJourneyApp.SimilarPublicSurfaces;

namespace InterfaceJourneyApp.ConcreteTypeRejection;

// This consumer specifically accepts MemoryContainerNoContract.
internal static class ConcreteOnlyProcessor
{
    public static void Process(MemoryContainerNoContract container)
    {
        container.Put(10);
        container.Put(20);

        Console.WriteLine($"Concrete processor removed: {container.Remove()}");
    }
}
