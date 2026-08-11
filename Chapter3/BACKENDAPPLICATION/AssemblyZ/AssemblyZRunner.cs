using AssemblyX;

namespace AssemblyZ;

public static class AssemblyZRunner
{
    public static void Run()
    {
        Console.WriteLine("\nASSEMBLY Z — OBSERVERS FROM ANOTHER ASSEMBLY");

        ClassM objM = new();
        objM.ShowDerivedOtherAssemblyAccess();

        ClassN objN = new();
        objN.ShowUnrelatedOtherAssemblyAccess();
    }

    public static void ShowReferencedAssemblyAvailable()
    {
        Console.WriteLine(
            "AssemblyZ.dll was located through a binary reference.");
    }
}
