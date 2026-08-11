namespace AssemblyX;

// ADDITIONAL INVALID CASES.
//
// Uncomment only ONE case at a time.
// Build, read the error, and comment the case again.


// TOP-LEVEL PRIVATE — DOES NOT COMPILE.
//
// private class InvalidTopLevelPrivate
// {
// }


// TOP-LEVEL PROTECTED — DOES NOT COMPILE.
//
// protected class InvalidTopLevelProtected
// {
// }


// TOP-LEVEL PRIVATE PROTECTED — DOES NOT COMPILE.
//
// private protected class InvalidTopLevelPrivateProtected
// {
// }


// FILE INSIDE A CLASS — DOES NOT COMPILE.
//
// public class InvalidNestedFileContainer
// {
//     file class InvalidNestedFile
//     {
//     }
// }


// INTERNAL CONTAINER — DOES NOT EXPOSE THE PUBLIC NESTED TYPE EXTERNALLY.
//
// internal class InternalContainer
// {
//     public class NestedPublicInsideInternal
//     {
//     }
// }
