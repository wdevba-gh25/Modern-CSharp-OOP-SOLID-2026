namespace AssemblyX;

// CLASSB
// ACCESSIBILITY AXIS: public.
// CAPABILITY AXIS: sealed.
//
// It derives from ClassA, implements MethodA1(), and can be instantiated
// and cannot be used as a base class.
public sealed class ClassB : ClassA
{
    public override void MethodA1()
    {
        Console.WriteLine("ClassB.MethodA1(): concrete implementation of ClassA.");
    }
}
