using GenericInterfacesApp.Shared;

namespace GenericInterfacesApp.StaticAbstractContracts;

internal static class StaticAbstractContractTour
{
    public static void Run()
    {
        TourHeader.Print("6.25", "Static abstract interface contracts");

        // The generic algorithm resolves Product.Create and Ticket.Create through T.
        Product product = StaticFactoryAlgorithms.CreateFromText<Product>("  Monitor  ");
        Ticket ticket = StaticFactoryAlgorithms.CreateFromText<Ticket>("42");

        Console.WriteLine($"Product: {product.Name}");
        Console.WriteLine($"Ticket: {ticket.Number}");
        Console.WriteLine("The same generic algorithm called the static Create implementation of each T.");
    }
}
