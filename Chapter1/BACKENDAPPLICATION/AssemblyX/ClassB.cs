namespace AssemblyX;

// ClassB derives from ClassA and both classes are inside AssemblyX.
public class ClassB : ClassA
{
    public string fieldB1 = "ClassB.fieldB1 — public";

    public void MethodB1()
    {
        Console.WriteLine("ClassB.MethodB1() — public");
    }

    public void ShowInheritedAccess()
    {
        Console.WriteLine("\nCLASS B : CLASS A — derived class, inside AssemblyX");

        Console.WriteLine(fieldA1); // public: compiles.
        MethodA1();

        Console.WriteLine(fieldA2); // internal: compiles; same AssemblyX.
        MethodA2();

        Console.WriteLine(fieldA3); // protected: compiles; ClassB derives from ClassA.
        MethodA3();

        // PRIVATE (-) — DOES NOT COMPILE.
        // ClassB is not ClassA. Inheritance does not open private members.
        // Uncomment only ONE of these lines, build, observe the error,
        // and comment it again before trying the next one.
        // Console.WriteLine(fieldA4);
        // MethodA4();

        Console.WriteLine(fieldA5); // protected internal: compiles through both routes.
        MethodA5();

        Console.WriteLine(fieldA6); // private protected: compiles; derived class + same assembly.
        MethodA6();
    }
}
