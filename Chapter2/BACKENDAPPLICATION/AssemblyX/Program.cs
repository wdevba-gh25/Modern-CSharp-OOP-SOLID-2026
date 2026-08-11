using AssemblyZ;

namespace AssemblyX;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("CS_CT_AM_V1 — BACKENDAPPLICATION");
        Console.WriteLine("Class types, accessibility, and capabilities\n");

        // ABSTRACT:
        // No new ClassA() is created.
        // A ClassA reference pointing to a concrete derived object is used.
        ClassA objA = new ClassB();
        Console.WriteLine($"ClassA/ClassB fieldA1 = {objA.fieldA1}");
        objA.MethodA1();

        // SEALED:
        ClassB objB = new();
        objB.MethodA1();

        // INTERNAL, CONCRETE:
        ClassD objD = new();
        Console.WriteLine($"ClassD.fieldD1 = {objD.fieldD1}");
        objD.MethodD1();

        // INTERNAL SEALED:
        ClassE objE = new();
        Console.WriteLine($"ClassE inherits fieldD1 = {objE.fieldD1}");
        objE.MethodD1();
        objE.MethodE1();

        // STATIC:
        Console.WriteLine($"ClassS.fieldS1 = {ClassS.fieldS1}");
        ClassS.MethodS1();

        // FILE:
        // Program.cs cannot name ClassF directly.
        // It uses the bridge defined inside the same ClassF.cs file.
        ClassFFileContext.ShowFileLocalClass();

        // PUBLIC CONCRETE CLASS FROM ASSEMBLYZ:
        ClassM objM = new();
        Console.WriteLine($"ClassM.fieldM1 = {objM.fieldM1}");
        objM.MethodM1();
    }
}
