namespace InterfaceJourneyApp.Shared;

// Formats the header for each console exercise.
internal static class TourHeader
{
    public static void Show(string number, string title)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 82));
        Console.WriteLine($"{number} — {title}");
        Console.WriteLine(new string('=', 82));
    }
}
