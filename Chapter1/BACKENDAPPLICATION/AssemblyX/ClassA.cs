namespace AssemblyX;

// All classes in this laboratory are public.
// The current stage studies only the accessibility of fields and methods.
public class ClassA
{
    // A1 — PUBLIC (+)
    public string fieldA1 = "ClassA.fieldA1 — public";

    public void MethodA1()
    {
        Console.WriteLine("ClassA.MethodA1() — public");
    }

    // A2 — INTERNAL (i, didactic symbol used by this laboratory)
    internal string fieldA2 = "ClassA.fieldA2 — internal";

    internal void MethodA2()
    {
        Console.WriteLine("ClassA.MethodA2() — internal");
    }

    // A3 — PROTECTED (#)
    protected string fieldA3 = "ClassA.fieldA3 — protected";

    protected void MethodA3()
    {
        Console.WriteLine("ClassA.MethodA3() — protected");
    }

    // A4 — PRIVATE (-)
    private string fieldA4 = "ClassA.fieldA4 — private";

    private void MethodA4()
    {
        Console.WriteLine("ClassA.MethodA4() — private");
    }

    // A5 — PROTECTED INTERNAL (#i, didactic symbol)
    protected internal string fieldA5 = "ClassA.fieldA5 — protected internal";

    protected internal void MethodA5()
    {
        Console.WriteLine("ClassA.MethodA5() — protected internal");
    }

    // A6 — PRIVATE PROTECTED (-#, didactic symbol)
    private protected string fieldA6 = "ClassA.fieldA6 — private protected";

    private protected void MethodA6()
    {
        Console.WriteLine("ClassA.MethodA6() — private protected");
    }

    public void ShowOwnMembers()
    {
        Console.WriteLine("\nCLASS A — code inside the class that declares the members");

        // Inside ClassA, all six access levels are accessible.
        Console.WriteLine(fieldA1);
        MethodA1();

        Console.WriteLine(fieldA2);
        MethodA2();

        Console.WriteLine(fieldA3);
        MethodA3();

        Console.WriteLine(fieldA4);
        MethodA4();

        Console.WriteLine(fieldA5);
        MethodA5();

        Console.WriteLine(fieldA6);
        MethodA6();
    }
}
