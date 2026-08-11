using GenericInterfacesApp.Constraints;
using GenericInterfacesApp.GenericType;
using GenericInterfacesApp.StaticAbstractContracts;

namespace GenericInterfacesApp;

// This file must remain fully commented during a normal build.
// Uncomment ONE case at a time, rebuild, read the compiler error, then comment it again.
internal static class InvalidCases
{
    public static void ReviewOnly()
    {
        // CASE 1 — Closed constructed types are different.
        // Box<int> numbers = new(10);
        // Box<string> texts = numbers;

        // CASE 2 — An unconstrained T does not guarantee Name.
        // static void ShowNameWithoutConstraint<T>(T value)
        // {
        //     Console.WriteLine(value.Name);
        // }

        // CASE 3 — int does not implement INamed.
        // ConstrainedAlgorithms.EchoNamed(10);

        // CASE 4 — new T() requires where T : new().
        // static T CreateWithoutConstraint<T>()
        // {
        //     return new T();
        // }

        // CASE 5 — DateTime does not implement ITextFactory<DateTime>.
        // DateTime date = StaticFactoryAlgorithms.CreateFromText<DateTime>("2026-01-01");

        // CASE 6 — A static abstract member is not called through the interface name.
        // Product product = ITextFactory<Product>.Create("Monitor");

        // CASE 7 — Create is static, not an instance member.
        // Product existing = new("Monitor");
        // Product another = existing.Create("Keyboard");

        // CASE 8 — This compiles, but throws a RuntimeBinderException at runtime.
        // dynamic lateBound = 10;
        // lateBound.MemberThatDoesNotExist();
    }
}
