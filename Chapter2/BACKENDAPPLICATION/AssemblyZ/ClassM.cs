namespace AssemblyZ;

// CLASSM
// ACCESSIBILITY AXIS: public.
// CAPABILITY AXIS: ordinary concrete class.
//
// It can be instantiated.
// It can be used as a base class.
// It can be named from assemblies that reference AssemblyZ.
public class ClassM
{
    public int fieldM1 = 100;

    public void MethodM1()
    {
        Console.WriteLine("ClassM.MethodM1(): public concrete class from AssemblyZ.");
    }
}
