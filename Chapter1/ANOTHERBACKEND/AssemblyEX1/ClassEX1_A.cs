using AssemblyX;
using AssemblyZ;

namespace AssemblyEX1;

// No additional external class was added.
// The original ClassEX1_A now derives from ClassA to demonstrate the
// valid protected case across a different assembly.
public class ClassEX1_A : ClassA
{
    public void ShowExternalAccess()
    {
        Console.WriteLine("\nCLASS EX1_A : CLASS A — external derived class inside AssemblyEX1");

        Console.WriteLine(fieldA1); // public: compiles.
        MethodA1();

        // INTERNAL (i) — DOES NOT COMPILE.
        // ClassEX1_A is in AssemblyEX1, not in AssemblyX.
        // Uncomment only one line, build, observe the error, and comment it again.
        // Console.WriteLine(fieldA2);
        // MethodA2();

        Console.WriteLine(fieldA3); // protected: compiles because derives from ClassA.
        MethodA3();

        // PRIVATE (-) — DOES NOT COMPILE.
        // ClassEX1_A derives from ClassA, but private remains inside ClassA.
        // Console.WriteLine(fieldA4);
        // MethodA4();

        Console.WriteLine(fieldA5); // protected internal: compiles through protected.
        MethodA5();

        // PRIVATE PROTECTED (-#) — DOES NOT COMPILE.
        // Inheritance exists, but ClassEX1_A is not inside AssemblyX.
        // Console.WriteLine(fieldA6);
        // MethodA6();

        Console.WriteLine("\nCLASS EX1_A accessing ClassM as an unrelated class");
        ClassM objM = new();

        Console.WriteLine(objM.fieldM1); // public: compiles.
        objM.MethodM1();

        // The following five cases do not compile from ClassEX1_A.
        // Try only ONE line per build, then comment it again.

        // Console.WriteLine(objM.fieldM2); // internal: AssemblyEX1 != AssemblyZ.
        // objM.MethodM2();

        // Console.WriteLine(objM.fieldM3); // protected: does not derive from ClassM.
        // objM.MethodM3();

        // Console.WriteLine(objM.fieldM4); // private: only ClassM.
        // objM.MethodM4();

        // Console.WriteLine(objM.fieldM5); // protected internal: neither access route applies.
        // objM.MethodM5();

        // Console.WriteLine(objM.fieldM6); // private protected: neither condition applies.
        // objM.MethodM6();
    }
}
