using GenericInterfacesApp.Shared;

namespace GenericInterfacesApp.GenericType;

internal static class GenericTypeTour
{
    public static void Run()
    {
        TourHeader.Print("6.7", "Generic types and closed constructed types");

        // Each variable uses a different closed constructed type.
        Box<int> numberBox = new(10);
        Box<string> textBox = new("hello");

        Console.WriteLine($"{numberBox.GetType().Name} stores int: {numberBox.Value}");
        Console.WriteLine($"{textBox.GetType().Name} stores string: {textBox.Value}");

        Console.WriteLine($"Same runtime type? {numberBox.GetType() == textBox.GetType()}");
        Console.WriteLine("Observe: Box<int> and Box<string> are different constructed types.");
    }
}
