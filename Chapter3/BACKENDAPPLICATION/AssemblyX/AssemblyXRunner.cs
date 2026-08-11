namespace AssemblyX;

public static class AssemblyXRunner
{
    public static void Run()
    {
        Console.WriteLine("ASSEMBLY X — CONTAINING CLASS AND INTERNAL OBSERVERS");

        ClassA objA = new();
        objA.ShowFromContainingClass();

        ClassB objB = new();
        objB.ShowDerivedSameAssemblyAccess();

        ClassD objD = new();
        objD.ShowUnrelatedSameAssemblyAccess();
    }
}
