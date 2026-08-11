using AssemblyX;

namespace AssemblyEX1;

// INVALID EXTERNAL CASES.
//
// Uncomment only ONE case at a time.
// Build, read the error, and comment the case again.


// INTERNAL — DOES NOT COMPILE.
//
// public class InvalidFromNestedInternal : ClassA.NestedInternal
// {
// }


// PROTECTED FROM AN UNRELATED CLASS — DOES NOT COMPILE.
//
// public class InvalidFromNestedProtected : ClassA.NestedProtected
// {
// }


// PRIVATE — DOES NOT COMPILE.
//
// public class InvalidFromNestedPrivate : ClassA.NestedPrivate
// {
// }


// PROTECTED INTERNAL FROM AN EXTERNAL UNRELATED CLASS — DOES NOT COMPILE.
//
// public class InvalidFromNestedProtectedInternal
//     : ClassA.NestedProtectedInternal
// {
// }


// PRIVATE PROTECTED FROM ANOTHER ASSEMBLY — DOES NOT COMPILE.
//
// public class InvalidFromNestedPrivateProtected
//     : ClassA.NestedPrivateProtected
// {
// }
