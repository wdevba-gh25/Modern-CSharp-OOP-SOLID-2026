namespace AssemblyZ;

// All classes in this laboratory are public.
public class ClassM
{
    public string fieldM1 = "ClassM.fieldM1 — public";

    public void MethodM1()
    {
        Console.WriteLine("ClassM.MethodM1() — public");
    }

    internal string fieldM2 = "ClassM.fieldM2 — internal";

    internal void MethodM2()
    {
        Console.WriteLine("ClassM.MethodM2() — internal");
    }

    protected string fieldM3 = "ClassM.fieldM3 — protected";

    protected void MethodM3()
    {
        Console.WriteLine("ClassM.MethodM3() — protected");
    }

    private string fieldM4 = "ClassM.fieldM4 — private";

    private void MethodM4()
    {
        Console.WriteLine("ClassM.MethodM4() — private");
    }

    protected internal string fieldM5 = "ClassM.fieldM5 — protected internal";

    protected internal void MethodM5()
    {
        Console.WriteLine("ClassM.MethodM5() — protected internal");
    }

    private protected string fieldM6 = "ClassM.fieldM6 — private protected";

    private protected void MethodM6()
    {
        Console.WriteLine("ClassM.MethodM6() — private protected");
    }

    public void ShowOwnMembers()
    {
        Console.WriteLine("\nCLASS M — code inside the class that declares the members");

        Console.WriteLine(fieldM1);
        MethodM1();
        Console.WriteLine(fieldM2);
        MethodM2();
        Console.WriteLine(fieldM3);
        MethodM3();
        Console.WriteLine(fieldM4);
        MethodM4();
        Console.WriteLine(fieldM5);
        MethodM5();
        Console.WriteLine(fieldM6);
        MethodM6();
    }
}
