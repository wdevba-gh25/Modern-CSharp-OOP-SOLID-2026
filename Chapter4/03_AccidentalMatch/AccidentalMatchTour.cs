using InterfaceJourneyApp.Shared;

namespace InterfaceJourneyApp.AccidentalMatch;

// Demonstrates that a public similarity can disappear as a class evolves.
internal static class AccidentalMatchTour
{
    public static void Run()
    {
        TourHeader.Show("3", "THE PUBLIC MATCH COULD HAVE BEEN ACCIDENTAL");

        MemoryContainerWithExtraOperation memory = new();
        memory.Put(30);

        Console.WriteLine($"CountItems() exists only on the evolved concrete class: {memory.CountItems()}");
        Console.WriteLine("A consumer typed as that concrete class may legally depend on the new member.");
        Console.WriteLine("The compiler must not invent a contract from a temporary coincidence.");
    }
}
