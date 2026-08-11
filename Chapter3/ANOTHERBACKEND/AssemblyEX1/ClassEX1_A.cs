using AssemblyX;

namespace AssemblyEX1;

// CLASSEX1_A
// Derives from ClassA.
// Lives in another backend and another assembly.
//
// INHERITANCE = YES
// SAME ASSEMBLY = NO
// REFERENCE TO ASSEMBLYX.DLL = YES
public class ClassEX1_A : ClassA
{
    public void ShowDerivedExternalBackendAccess()
    {
        Console.WriteLine("\nCLASSEX1_A — DERIVED FROM ANOTHER BACKEND");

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

        // INTERNAL — DOES NOT COMPILE.
        // NestedInternal objInternal = new();

        // PRIVATE — DOES NOT COMPILE.
        // NestedPrivate objPrivate = new();

        // PRIVATE PROTECTED — DOES NOT COMPILE.
        // Inheritance exists, but the same-AssemblyX condition is missing.
        // NestedPrivateProtected objPrivateProtected = new();
    }

    // The new derived class cannot be public because NestedProtected
    // has more restricted accessibility.
    // Keeping it private avoids CS0060.
    private sealed class DerivedFromNestedProtected : NestedProtected
    {
    }

    // DOES NOT COMPILE — CS0060:
    //
    // public class InvalidPublicDerivedFromNestedProtected
    //     : NestedProtected
    // {
    // }
}
