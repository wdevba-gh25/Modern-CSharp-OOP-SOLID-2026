namespace AssemblyX;

// CLASSA
// Containing class public.
//
// All nested classes in the main case are concrete,
// not sealed, and have public members.
// The only observed difference is TYPE accessibility.
public class ClassA
{
    private int fieldA0 = 900;

    public class NestedPublic
    {
        public int fieldNPub1 = 1;

        public void MethodNPub1()
        {
            Console.WriteLine("NestedPublic: public.");
        }
    }

    internal class NestedInternal
    {
        public int fieldNInt1 = 2;

        public void MethodNInt1()
        {
            Console.WriteLine("NestedInternal: internal.");
        }
    }

    protected class NestedProtected
    {
        public int fieldNPro1 = 3;

        public void MethodNPro1()
        {
            Console.WriteLine("NestedProtected: protected.");
        }
    }

    private class NestedPrivate
    {
        public int fieldNPri1 = 4;

        public void MethodNPri1()
        {
            Console.WriteLine("NestedPrivate: private.");
        }

        // The nested class can access ClassA's private field
        // when it receives a concrete ClassA instance.
        public int ReadContainingPrivateField(ClassA owner)
        {
            return owner.fieldA0;
        }
    }

    protected internal class NestedProtectedInternal
    {
        public int fieldNPI1 = 5;

        public void MethodNPI1()
        {
            Console.WriteLine("NestedProtectedInternal: protected internal.");
        }
    }

    private protected class NestedPrivateProtected
    {
        public int fieldNPP1 = 6;

        public void MethodNPP1()
        {
            Console.WriteLine("NestedPrivateProtected: private protected.");
        }
    }

    // No modifier: private by default.
    class NestedDefault
    {
        public void MethodDefault()
        {
            Console.WriteLine("NestedDefault: private by default.");
        }
    }

    public void ShowFromContainingClass()
    {
        Console.WriteLine("\nCLASSA — SAME CONTAINING CLASS");

        NestedPublic objPublic = new();
        Console.WriteLine($"NestedPublic.fieldNPub1 = {objPublic.fieldNPub1}");
        objPublic.MethodNPub1();

        NestedInternal objInternal = new();
        Console.WriteLine($"NestedInternal.fieldNInt1 = {objInternal.fieldNInt1}");
        objInternal.MethodNInt1();

        NestedProtected objProtected = new();
        Console.WriteLine($"NestedProtected.fieldNPro1 = {objProtected.fieldNPro1}");
        objProtected.MethodNPro1();

        NestedPrivate objPrivate = new();
        Console.WriteLine($"NestedPrivate.fieldNPri1 = {objPrivate.fieldNPri1}");
        objPrivate.MethodNPri1();
        Console.WriteLine(
            $"NestedPrivate reads ClassA.fieldA0 = {objPrivate.ReadContainingPrivateField(this)}");

        NestedProtectedInternal objProtectedInternal = new();
        Console.WriteLine(
            $"NestedProtectedInternal.fieldNPI1 = {objProtectedInternal.fieldNPI1}");
        objProtectedInternal.MethodNPI1();

        NestedPrivateProtected objPrivateProtected = new();
        Console.WriteLine(
            $"NestedPrivateProtected.fieldNPP1 = {objPrivateProtected.fieldNPP1}");
        objPrivateProtected.MethodNPP1();

        NestedDefault objDefault = new();
        objDefault.MethodDefault();
    }
}
