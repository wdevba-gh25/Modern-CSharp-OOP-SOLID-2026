using GenericInterfacesApp.Shared;

namespace GenericInterfacesApp.StaticVirtualContracts;

internal static class StaticVirtualContractTour
{
    public static void Run()
    {
        TourHeader.Print("6.31", "Static virtual defaults and specific implementations");

        // Product replaces the default label; ticket intentionally uses the interface default.
        LabeledProduct product =
            LabeledFactoryAlgorithms.CreateAndShow<LabeledProduct>("Monitor");

        DefaultLabeledTicket ticket =
            LabeledFactoryAlgorithms.CreateAndShow<DefaultLabeledTicket>("42");

        Console.WriteLine($"Values: {product.Name}, {ticket.Number}");
        Console.WriteLine("Product overrides TypeLabel; ticket uses the interface default.");
    }
}
