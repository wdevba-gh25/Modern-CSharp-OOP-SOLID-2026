namespace AssemblyX;

// CLASSD
// Does not derive from ClassA.
// Lives insidel same AssemblyX.
//
// INHERITANCE = NO
// SAME ASSEMBLY = YES
public class ClassD
{
    public void ShowUnrelatedSameAssemblyAccess()
    {
        Console.WriteLine("\nCLASSD — UNRELATED CLASS INSIDE ASSEMBLYX");

        ClassA.NestedPublic objPublic = new();
        objPublic.MethodNPub1();

        ClassA.NestedInternal objInternal = new();
        objInternal.MethodNInt1();

        ClassA.NestedProtectedInternal objProtectedInternal = new();
        objProtectedInternal.MethodNPI1();

        // PROTECTED — DOES NOT COMPILE.
        // ClassA.NestedProtected objProtected = new();

        // PRIVATE — DOES NOT COMPILE.
        // ClassA.NestedPrivate objPrivate = new();

        // PRIVATE PROTECTED — DOES NOT COMPILE.
        // ClassA.NestedPrivateProtected objPrivateProtected = new();
    }
}
