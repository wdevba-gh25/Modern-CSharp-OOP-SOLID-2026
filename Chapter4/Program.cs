using InterfaceJourneyApp.AccidentalMatch;
using InterfaceJourneyApp.Conclusions;
using InterfaceJourneyApp.ConcreteTypeRejection;
using InterfaceJourneyApp.DefaultInterfaceMembers;
using InterfaceJourneyApp.ExplicitImplementation;
using InterfaceJourneyApp.FormalContract;
using InterfaceJourneyApp.InterfaceInheritance;
using InterfaceJourneyApp.InterfaceReferenceAndDispatch;
using InterfaceJourneyApp.MultipleInterfaces;
using InterfaceJourneyApp.SimilarPublicSurfaces;

namespace InterfaceJourneyApp;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("CS_INTERFACE_CH5_V3 — C# INTERFACES");
        Console.WriteLine("C# 14 / .NET 10 / Visual Studio 2026");

        // Enable only one exercise at a time.
        // Run it, inspect the code and output, comment it, and continue with the next exercise.
        SimilarPublicSurfacesTour.Run();
        // ConcreteTypeRejectionTour.Run();
        // AccidentalMatchTour.Run();
        // FormalContractTour.Run();
        // InterfaceReferenceAndDispatchTour.Run();
        // InterfaceInheritanceTour.Run();
        // MultipleInterfacesTour.Run();
        // ExplicitImplementationTour.Run();
        // DefaultInterfaceMembersTour.Run();
        // Chapter5Conclusions.Run();

        Console.WriteLine();
        Console.WriteLine("Exercise finished. Enable the next tour in Program.cs when ready.");
    }
}
