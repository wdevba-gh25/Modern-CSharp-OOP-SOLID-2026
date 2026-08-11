using AssemblyX;

namespace AssemblyEX1;

// CLASSEX1_A
// ACCESSIBILITY AXIS: public.
// CAPABILITY AXIS: sealed.
//
// ClassEX1_A lives in AssemblyEX1 and derives from ClassA,
// which lives inside AssemblyX.dll.
//
// This is possible because:
// - ClassA is public;
// - AssemblyEX1 references AssemblyX.dll;
// - ClassA is abstract and can be used as a base class.
public sealed class ClassEX1_A : ClassA
{
    public override void MethodA1()
    {
        Console.WriteLine(
            "ClassEX1_A.MethodA1(): external implementation of ClassA.");
    }

    public void ShowExternalAbstractInheritance()
    {
        Console.WriteLine($"ClassEX1_A hereda fieldA1 = {fieldA1}");
        MethodA1();
    }
}
