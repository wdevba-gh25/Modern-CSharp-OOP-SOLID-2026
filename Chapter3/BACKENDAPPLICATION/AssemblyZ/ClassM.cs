using AssemblyX;

namespace AssemblyZ;

// CLASSM
// Derives from ClassA.
// Lives inside AssemblyZ.
//
// INHERITANCE = YES
// SAME ASSEMBLY = NO
// PROJECT REFERENCE = YES
public class ClassM : ClassA
{
    public void ShowDerivedOtherAssemblyAccess()
    {
        Console.WriteLine("\nCLASSM — DERIVED FROM ASSEMBLYZ");

        NestedPublic objPublic = new();
        objPublic.MethodNPub1();

        NestedProtected objProtected = new();
        objProtected.MethodNPro1();

        NestedProtectedInternal objProtectedInternal = new();
        objProtectedInternal.MethodNPI1();

        // NestedProtected can be used as a base class inside
        // the permitted derived context.
        DerivedFromNestedProtected objDerived = new();
        objDerived.MethodNPro1();

        // INTERNAL — DOES NOT COMPILE OUTSIDE ASSEMBLYX.
        // NestedInternal objInternal = new();

        // PRIVATE — DOES NOT COMPILE.
        // NestedPrivate objPrivate = new();

        // PRIVATE PROTECTED — DOES NOT COMPILE.
        // Inheritance exists, but the same-AssemblyX condition is missing.
        // NestedPrivateProtected objPrivateProtected = new();
    }

    // NestedProtected is accessible inside this derived class,
    // so it can also be used as a base class.
    //
    // The new derived class CANNOT be public because its base class
    // base protected has more restricted accessibility.
    // Keeping it private avoids CS0060.
    private sealed class DerivedFromNestedProtected : NestedProtected
    {
    }

    // DOES NOT COMPILE — CS0060:
    // a public derived class would be more accessible than its protected base.
    //
    // public class InvalidPublicDerivedFromNestedProtected
    //     : NestedProtected
    // {
    // }
}
