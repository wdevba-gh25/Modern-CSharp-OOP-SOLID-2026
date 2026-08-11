namespace AssemblyX;

// CLASSB
// Derives from ClassA.
// Lives insidel same AssemblyX.
//
// INHERITANCE = YES
// SAME ASSEMBLY = YES
public class ClassB : ClassA
{
    public void ShowDerivedSameAssemblyAccess()
    {
        Console.WriteLine("\nCLASSB — DERIVED INSIDE ASSEMBLYX");

        NestedPublic objPublic = new();
        objPublic.MethodNPub1();

        NestedInternal objInternal = new();
        objInternal.MethodNInt1();

        NestedProtected objProtected = new();
        objProtected.MethodNPro1();

        NestedProtectedInternal objProtectedInternal = new();
        objProtectedInternal.MethodNPI1();

        NestedPrivateProtected objPrivateProtected = new();
        objPrivateProtected.MethodNPP1();

        // PRIVATE — DOES NOT COMPILE.
        // NestedPrivate objPrivate = new();

        // DEFAULT PRIVATE — DOES NOT COMPILE.
        // NestedDefault objDefault = new();
    }
}
