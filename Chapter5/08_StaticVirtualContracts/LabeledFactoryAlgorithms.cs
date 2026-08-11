namespace GenericInterfacesApp.StaticVirtualContracts;

internal static class LabeledFactoryAlgorithms
{
    public static T CreateAndShow<T>(string text)
        where T : ITextFactoryWithLabel<T>
    {
        Console.WriteLine($"Factory label: {T.TypeLabel}");

        T value = T.Create(text);

        object? boxed = value;
        Console.WriteLine($"Created runtime type: {boxed?.GetType().Name ?? "<null>"}");
        return value;
    }
}
