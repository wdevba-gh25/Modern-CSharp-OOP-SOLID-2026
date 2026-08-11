using AssemblyX;

namespace AssemblyEX1;

// INVALID CASES FOR THE NEXT CHAPTER.
//
// INSTRUCTION:
// Uncomment only ONE case at a time.
// Build.
// Read the error.
// Comment it again before trying the next case.


// SEALED — DOES NOT COMPILE.
// ClassB is public, but sealed.
//
// public class InvalidExternalDerivedFromClassB : ClassB
// {
// }


// INTERNAL — DOES NOT COMPILE.
// ClassD exists inside AssemblyX, but it is internal.
//
// public class InvalidExternalDerivedFromClassD : ClassD
// {
// }


// STATIC — DOES NOT COMPILE.
// ClassS is public, but it cannot be used as a base class.
//
// public class InvalidExternalDerivedFromClassS : ClassS
// {
// }


// FILE — DOES NOT COMPILE.
// ClassF can only be named inside AssemblyX/ClassF.cs.
//
// public class InvalidExternalDerivedFromClassF : ClassF
// {
// }


// INTERNAL — DOES NOT COMPILE.
// Even though MethodD1() is public, ClassD cannot be named from AssemblyEX1.
//
// internal static class InvalidExternalClassDInstantiation
// {
//     public static void Run()
//     {
//         ClassD objD = new();
//         objD.MethodD1();
//     }
// }
