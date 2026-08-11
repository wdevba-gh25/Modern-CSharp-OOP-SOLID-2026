namespace AssemblyX;

// CLASSE
// ACCESSIBILITY AXIS: internal.
// CAPABILITY AXIS: sealed.
//
// ClassE derives from ClassD.
// It can be instantiated inside AssemblyX.
// No can be used as a base class.
internal sealed class ClassE : ClassD
{
    public void MethodE1()
    {
        Console.WriteLine("ClassE.MethodE1(): internal sealed class derived from ClassD.");
    }
}
