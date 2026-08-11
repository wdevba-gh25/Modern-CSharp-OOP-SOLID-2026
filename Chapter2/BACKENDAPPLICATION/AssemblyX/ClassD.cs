namespace AssemblyX;

// CLASSD
// ACCESSIBILITY AXIS: internal.
// CAPABILITY AXIS: ordinary concrete class.
//
// It can be instantiated and inherited within the boundaries of AssemblyX.
// Even if its members are public, another assembly cannot name ClassD.
internal class ClassD
{
    public int fieldD1 = 40;

    public void MethodD1()
    {
        Console.WriteLine("ClassD.MethodD1(): concrete class internal.");
    }
}
