using AssemblyX;
using AssemblyZ;

Console.WriteLine("ACCESS MODIFIERS LAB 2026 — BACKEND APPLICATION");

new ClassA().ShowOwnMembers();
new ClassB().ShowInheritedAccess();
new ClassD().ShowSameAssemblyAccess();
new ClassE().ShowAssemblyZAccess();

// ClassM lives in AssemblyZ. Its public method demonstrates that the class itself
// can access all of its members, including the most restrictive ones.
new ClassM().ShowOwnMembers();
