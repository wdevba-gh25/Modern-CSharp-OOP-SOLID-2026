namespace GenericInterfacesApp.GenericMethod;

internal static class GenericAlgorithms
{
    // T is a type parameter. The same selected type is used for input and output.
    public static T Echo<T>(T value)
    {
        return value;
    }

    public static void Show<T>(T value)
    {
        object? boxed = value;
        string runtimeType = boxed?.GetType().Name ?? "<null>";

        Console.WriteLine($"Type argument represented by T: {typeof(T).Name}");
        Console.WriteLine($"Runtime value type: {runtimeType}");
        Console.WriteLine($"Value: {value}");
    }
}
