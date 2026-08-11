namespace GenericInterfacesApp.RepeatedAlgorithms;

internal static class NonGenericDisplay
{
    // The algorithm is duplicated only because the parameter type changes.
    public static void ShowInt(int value)
    {
        Console.WriteLine($"Type: int — Value: {value}");
    }

    public static void ShowString(string value)
    {
        Console.WriteLine($"Type: string — Value: {value}");
    }

    // object accepts many values, but the static type inside this method is object.
    public static object EchoObject(object value)
    {
        return value;
    }
}
