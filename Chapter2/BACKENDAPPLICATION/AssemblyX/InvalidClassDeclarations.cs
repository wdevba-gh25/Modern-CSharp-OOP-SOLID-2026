namespace AssemblyX;

// INVALID CASES FOR THE NEXT CHAPTER.
//
// INSTRUCTION:
// Uncomment only ONE case at a time.
// Build.
// Read the error.
// Comment it again before trying the next case.


// ABSTRACT — DOES NOT COMPILE.
// ClassA is abstract and cannot be instantiated.
//
// internal static class InvalidAbstractInstantiation
// {
//     public static void Run()
//     {
//         ClassA objA = new ClassA();
//     }
// }


// SEALED — DOES NOT COMPILE.
// ClassB is sealed and cannot be used as a base class.
//
// public class InvalidDerivedFromClassB : ClassB
// {
// }


// STATIC — DOES NOT COMPILE.
// ClassS is static and cannot be used as a base class.
//
// public class InvalidDerivedFromClassS : ClassS
// {
// }


// STATIC — DOES NOT COMPILE.
// A static class cannot declare instance fields.
//
// public static class InvalidStaticInstanceMember
// {
//     public int fieldInvalid;
// }


// INCONSISTENT ACCESSIBILITY — DOES NOT COMPILE.
// ClassD is internal. A public class cannot expose it as a base class.
//
// public class InvalidPublicDerivedFromClassD : ClassD
// {
// }


// FILE — DOES NOT COMPILE IN THIS FILE.
// ClassF was declared inside ClassF.cs and cannot be named here.
//
// internal static class InvalidFileAccess
// {
//     public static void Run()
//     {
//         ClassF objF = new();
//     }
// }
