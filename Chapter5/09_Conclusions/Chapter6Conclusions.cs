using GenericInterfacesApp.Shared;

namespace GenericInterfacesApp.Conclusions;

internal static class Chapter6Conclusions
{
    public static void Run()
    {
        TourHeader.Print("6.40", "Chapter 6 conclusions");

        Console.WriteLine("T is a type parameter, not an object and not a runtime guess.");
        Console.WriteLine("Constraints tell the compiler which capabilities every valid T must provide.");
        Console.WriteLine("typeof(T), GetType(), pattern matching and dynamic answer different questions.");
        Console.WriteLine("Static abstract and static virtual contracts are used through constrained type parameters.");
    }
}
