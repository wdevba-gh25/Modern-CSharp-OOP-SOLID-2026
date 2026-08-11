using AssemblyX;

namespace AssemblyZ;

// CLASSN
// Does not derive from ClassA.
// Lives inside AssemblyZ.
//
// INHERITANCE = NO
// SAME ASSEMBLY = NO
// PROJECT REFERENCE = YES
public class ClassN
{
    public void ShowUnrelatedOtherAssemblyAccess()
    {
        Console.WriteLine("\nCLASSN — UNRELATED CLASS FROM ASSEMBLYZ");

        ClassA.NestedPublic objPublic = new();
        objPublic.MethodNPub1();

        // INTERNAL — DOES NOT COMPILE.
        // ClassA.NestedInternal objInternal = new();

        // PROTECTED — DOES NOT COMPILE.
        // ClassA.NestedProtected objProtected = new();

        // PRIVATE — DOES NOT COMPILE.
        // ClassA.NestedPrivate objPrivate = new();

        // PROTECTED INTERNAL — DOES NOT COMPILE.
        // There is no inheritance and no same-AssemblyX path.
        // ClassA.NestedProtectedInternal objProtectedInternal = new();

        // PRIVATE PROTECTED — DOES NOT COMPILE.
        // ClassA.NestedPrivateProtected objPrivateProtected = new();
    }

    // PUBLIC — COMPILES.
    public class DerivedFromNestedPublic : ClassA.NestedPublic
    {
    }
}
