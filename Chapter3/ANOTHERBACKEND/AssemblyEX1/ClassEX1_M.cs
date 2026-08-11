using AssemblyX;

namespace AssemblyEX1;

// CLASSEX1_M
// Does not derive from ClassA.
// Lives in another backend.
//
// INHERITANCE = NO
// SAME ASSEMBLY = NO
// REFERENCE TO ASSEMBLYX.DLL = YES
public class ClassEX1_M
{
    public void ShowUnrelatedExternalBackendAccess()
    {
        Console.WriteLine("\nCLASSEX1_M — UNRELATED CLASS FROM ANOTHER BACKEND");

        ClassA.NestedPublic objPublic = new();
        objPublic.MethodNPub1();

        // INTERNAL — DOES NOT COMPILE.
        // ClassA.NestedInternal objInternal = new();

        // PROTECTED — DOES NOT COMPILE.
        // ClassA.NestedProtected objProtected = new();

        // PRIVATE — DOES NOT COMPILE.
        // ClassA.NestedPrivate objPrivate = new();

        // PROTECTED INTERNAL — DOES NOT COMPILE.
        // ClassA.NestedProtectedInternal objProtectedInternal = new();

        // PRIVATE PROTECTED — DOES NOT COMPILE.
        // ClassA.NestedPrivateProtected objPrivateProtected = new();
    }

    public class DerivedFromNestedPublic : ClassA.NestedPublic
    {
    }
}
