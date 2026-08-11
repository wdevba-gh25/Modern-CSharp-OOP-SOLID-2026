namespace AssemblyX;

// ClassD does not derive from ClassA, but both classes are inside AssemblyX.
public class ClassD
{
    public string fieldD1 = "ClassD.fieldD1 — public";

    public void MethodD1()
    {
        Console.WriteLine("ClassD.MethodD1() — public");
    }

    public void ShowSameAssemblyAccess()
    {
        Console.WriteLine("\nCLASS D — unrelated to ClassA, inside AssemblyX");
        ClassA objA = new();

        Console.WriteLine(objA.fieldA1); // public: compiles.
        objA.MethodA1();

        Console.WriteLine(objA.fieldA2); // internal: compiles; same AssemblyX.
        objA.MethodA2();

        // PROTECTED (#) — DOES NOT COMPILE.
        // ClassD does not derive from ClassA.
        // Uncomment one line, build, observe the error, and comment it again.
        // Console.WriteLine(objA.fieldA3);
        // objA.MethodA3();

        // PRIVATE (-) — DOES NOT COMPILE.
        // Only code written inside ClassA can access it.
        // Console.WriteLine(objA.fieldA4);
        // objA.MethodA4();

        Console.WriteLine(objA.fieldA5); // protected internal: compiles through internal.
        objA.MethodA5();

        // PRIVATE PROTECTED (-#) — DOES NOT COMPILE.
        // ClassD shares AssemblyX, but does not derive from ClassA.
        // private protected requires both conditions.
        // Console.WriteLine(objA.fieldA6);
        // objA.MethodA6();
    }
}
