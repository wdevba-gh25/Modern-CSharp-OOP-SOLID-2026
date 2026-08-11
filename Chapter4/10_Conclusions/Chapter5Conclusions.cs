using InterfaceJourneyApp.Shared;

namespace InterfaceJourneyApp.Conclusions;

// Collects the conclusions verified by the previous exercises.
internal static class Chapter5Conclusions
{
    public static void Run()
    {
        TourHeader.Show("10", "KEY CONCLUSIONS");

        string[] conclusions =
        [
            "1. Similar public members do not create a formal relation.",
            "2. An interface declares a nominal contract.",
            "3. A consumer can depend on the contract instead of one implementation.",
            "4. The reference limits the visible view; the runtime object keeps its type.",
            "5. Interface dispatch selects the implementation of the runtime object.",
            "6. Interfaces can inherit more general contracts.",
            "7. One class can implement independent interfaces.",
            "8. Explicit implementation separates equal signatures with different meanings.",
            "9. Default members can evolve a contract with a fallback body.",
            "10. Private interface helpers support that body without becoming public API.",
            "11. An interface does not automatically make a design appropriate.",
            "12. The value of the abstraction depends on the problem it solves."
        ];

        foreach (string conclusion in conclusions)
        {
            Console.WriteLine(conclusion);
        }
    }
}
