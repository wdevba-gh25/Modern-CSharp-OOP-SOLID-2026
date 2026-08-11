using AssemblyZ;

namespace AssemblyX;

// The original relationship is preserved: ClassE derives from ClassD.
// That inheritance does NOT make ClassE a derived class of ClassA or ClassM.
public class ClassE : ClassD
{
    public string fieldE1 = "ClassE.fieldE1 — public";

    public void MethodE1()
    {
        Console.WriteLine("ClassE.MethodE1() — public");
    }

    public void ShowAssemblyZAccess()
    {
        Console.WriteLine("\nCLASS E : CLASS D — AssemblyX accessing ClassM in AssemblyZ");
        ClassM objM = new();

        Console.WriteLine(objM.fieldM1); // public: compiles because AssemblyX references AssemblyZ.
        objM.MethodM1();

        // INTERNAL (i) — DOES NOT COMPILE.
        // ClassE is in AssemblyX; fieldM2 and MethodM2 are limited to AssemblyZ.
        // Console.WriteLine(objM.fieldM2);
        // objM.MethodM2();

        // PROTECTED (#) — DOES NOT COMPILE.
        // ClassE derives from ClassD, not from ClassM.
        // Console.WriteLine(objM.fieldM3);
        // objM.MethodM3();

        // PRIVATE (-) — DOES NOT COMPILE.
        // Only ClassM can access it.
        // Console.WriteLine(objM.fieldM4);
        // objM.MethodM4();

        // PROTECTED INTERNAL (#i) — DOES NOT COMPILE HERE.
        // ClassE is not in AssemblyZ and does not derive from ClassM.
        // Console.WriteLine(objM.fieldM5);
        // objM.MethodM5();

        // PRIVATE PROTECTED (-#) — DOES NOT COMPILE.
        // ClassE does not derive from ClassM and belongs to another assembly.
        // Console.WriteLine(objM.fieldM6);
        // objM.MethodM6();
    }
}
