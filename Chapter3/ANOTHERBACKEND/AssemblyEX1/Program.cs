using AssemblyZ;

namespace AssemblyEX1;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("CS_NC_AM_V1 — ANOTHERBACKEND");
        Console.WriteLine("Nested classes observed through binary references\n");

        ClassEX1_A objA = new();
        objA.ShowDerivedExternalBackendAccess();

        ClassEX1_M objM = new();
        objM.ShowUnrelatedExternalBackendAccess();

        AssemblyZRunner.ShowReferencedAssemblyAvailable();
    }
}
