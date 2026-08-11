using GenericInterfacesApp.Conclusions;
using GenericInterfacesApp.Constraints;
using GenericInterfacesApp.GenericInterface;
using GenericInterfacesApp.GenericMethod;
using GenericInterfacesApp.GenericType;
using GenericInterfacesApp.RepeatedAlgorithms;
using GenericInterfacesApp.StaticAbstractContracts;
using GenericInterfacesApp.StaticVirtualContracts;
using GenericInterfacesApp.TypeInformation;

namespace GenericInterfacesApp;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("CS_INTERFACE_CH6_V1 — GENERICS <T> AND STATIC INTERFACE CONTRACTS");
        Console.WriteLine("C# 14 / .NET 10 / Visual Studio 2026");

        // Enable only one exercise at a time.
        // Run it, inspect the code and output, comment that call, and continue.
        RepeatedAlgorithmsTour.Run();
        // GenericMethodTour.Run();
        // GenericTypeTour.Run();
        // GenericInterfaceTour.Run();
        // ConstraintsTour.Run();
        // TypeInformationTour.Run();
        // StaticAbstractContractTour.Run();
        // StaticVirtualContractTour.Run();
        // Chapter6Conclusions.Run();

        Console.WriteLine();
        Console.WriteLine("Exercise finished. Enable the next tour in Program.cs when ready.");
    }
}
