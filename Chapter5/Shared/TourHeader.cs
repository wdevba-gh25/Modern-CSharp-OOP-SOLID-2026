namespace GenericInterfacesApp.Shared;

internal static class TourHeader
{
    public static void Print(string number, string title)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 78));
        Console.WriteLine($"{number} — {title}");
        Console.WriteLine(new string('=', 78));
    }
}
