namespace GenericInterfacesApp.Constraints;

internal static class ConstrainedAlgorithms
{
    // The interface constraint tells the compiler that every valid T has Name.
    public static T EchoNamed<T>(T value)
        where T : INamed
    {
        Console.WriteLine($"Name through constraint: {value.Name}");
        return value;
    }

    // The constructor constraint makes new T() a compile-time valid operation.
    public static T CreateEmpty<T>()
        where T : new()
    {
        return new T();
    }
}
