using GenericInterfacesApp.Shared;

namespace GenericInterfacesApp.Constraints;

internal static class ConstraintsTour
{
    public static void Run()
    {
        TourHeader.Print("6.13", "Constraints add guaranteed capabilities to T");

        // EchoNamed preserves NamedProduct while the INamed constraint enables Name.
        NamedProduct product = new("Monitor", 500m);
        NamedProduct sameProduct = ConstrainedAlgorithms.EchoNamed(product);

        Draft draft = ConstrainedAlgorithms.CreateEmpty<Draft>();

        Console.WriteLine($"Returned concrete type: {sameProduct.GetType().Name}");
        Console.WriteLine($"Created with new() constraint: {draft.Title}");
    }
}
