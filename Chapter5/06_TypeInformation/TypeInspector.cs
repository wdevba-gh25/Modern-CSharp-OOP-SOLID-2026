namespace GenericInterfacesApp.TypeInformation;

internal static class TypeInspector
{
    public static void Inspect<T>(T value)
    {
        object? boxed = value;

        Console.WriteLine($"typeof(T): {typeof(T).Name}");
        Console.WriteLine($"GetType(): {boxed?.GetType().Name ?? "<null>"}");
    }
}
