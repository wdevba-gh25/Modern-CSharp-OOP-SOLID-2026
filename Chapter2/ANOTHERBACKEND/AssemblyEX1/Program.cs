using AssemblyZ;

namespace AssemblyEX1;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("CS_CT_AM_V1 — ANOTHERBACKEND");
        Console.WriteLine("Cross-assembly inheritance and type visibility\n");

        ClassEX1_A objEX1 = new();
        objEX1.ShowExternalAbstractInheritance();

        ClassM objM = new();
        Console.WriteLine($"ClassM.fieldM1 = {objM.fieldM1}");
        objM.MethodM1();

        // ClassD, ClassE, and ClassF cannot be named here.
        // ClassB and ClassS are public, but they cannot be used as base classes.
        // The cases are documented and commented out in
        // InvalidExternalClassDeclarations.cs.
    }
}
